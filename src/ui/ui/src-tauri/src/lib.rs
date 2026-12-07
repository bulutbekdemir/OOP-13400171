use serde_json::Value;
use std::ffi::OsString;
use std::io::{BufRead, BufReader, Write};
use std::process::{Child, ChildStdin, ChildStdout, Command, Stdio};
use std::sync::Mutex;
use tauri::State;

struct Backend {
    child: Child,
    input: ChildStdin,
    output: BufReader<ChildStdout>,
}

impl Drop for Backend {
    fn drop(&mut self) {
        let _ = self.child.kill();
        let _ = self.child.wait();
    }
}

fn start_backend(dll: OsString) -> Backend {
    let mut child = Command::new("dotnet")
        .arg(&dll)
        .stdin(Stdio::piped())
        .stdout(Stdio::piped())
        .spawn()
        .unwrap_or_else(|error| {
            panic!(
                "Could not start dotnet for {}: {error}",
                dll.to_string_lossy()
            )
        });

    let input = child.stdin.take().expect("Missing C# stdin");
    let output = child.stdout.take().expect("Missing C# stdout");

    Backend {
        child,
        input,
        output: BufReader::new(output),
    }
}

fn forward_request(request: Value, backend: &mut Backend) -> Result<Value, String> {
    writeln!(backend.input, "{request}").map_err(|error| error.to_string())?;
    backend.input.flush().map_err(|error| error.to_string())?;

    let mut reply = String::new();
    let bytes_read = backend
        .output
        .read_line(&mut reply)
        .map_err(|error| error.to_string())?;

    if bytes_read == 0 {
        return Err("The C# process closed without replying. Check the Tauri terminal.".into());
    }

    serde_json::from_str(&reply).map_err(|error| error.to_string())
}

struct Backends {
    animals: Mutex<Backend>,
    municipality: Option<Mutex<Backend>>,
}

#[tauri::command]
fn animal_request(request: Value, backends: State<'_, Backends>) -> Result<Value, String> {
    let mut backend = backends.animals.lock().map_err(|error| error.to_string())?;
    forward_request(request, &mut backend)
}

#[tauri::command]
fn municipality_request(request: Value, backends: State<'_, Backends>) -> Result<Value, String> {
    let municipality = backends
        .municipality
        .as_ref()
        .ok_or("Set MUNICIPALITY_DLL to the full path of the published municipality DLL.")?;
    let mut backend = municipality.lock().map_err(|error| error.to_string())?;
    forward_request(request, &mut backend)
}

pub fn run() {
    let animals_dll = std::env::var_os("HOMEWORK_DLL")
        .expect("Set HOMEWORK_DLL to the full path of your published C# DLL.");
    let municipality =
        std::env::var_os("MUNICIPALITY_DLL").map(|dll| Mutex::new(start_backend(dll)));

    tauri::Builder::default()
        .manage(Backends {
            animals: Mutex::new(start_backend(animals_dll)),
            municipality,
        })
        .invoke_handler(tauri::generate_handler![
            animal_request,
            municipality_request
        ])
        .run(tauri::generate_context!())
        .expect("Could not run Tauri.");
}
