use serde_json::Value;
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

#[tauri::command]
fn animal_request(
    request: Value,
    backend: State<'_, Mutex<Backend>>,
) -> Result<Value, String> {
    // Hold the lock until the reply arrives so two calls cannot mix their replies.
    let mut backend = backend.lock().map_err(|error| error.to_string())?;

    writeln!(backend.input, "{request}").map_err(|error| error.to_string())?;
    backend.input.flush().map_err(|error| error.to_string())?;

    let mut reply = String::new();
    let bytes_read = backend.output
        .read_line(&mut reply)
        .map_err(|error| error.to_string())?;

    if bytes_read == 0 {
        return Err("The C# process closed without replying.".into());
    }

    serde_json::from_str(&reply).map_err(|error| error.to_string())
}

pub fn run() {
    let dll = std::env::var("HOMEWORK_DLL")
        .expect("Set HOMEWORK_DLL to the full path of your published C# DLL.");

    let mut child = Command::new("dotnet")
        .arg(dll)
        .stdin(Stdio::piped())
        .stdout(Stdio::piped())
        .spawn()
        .expect("Could not start the C# app with dotnet.");

    let input = child.stdin.take().expect("Missing C# stdin.");
    let output = child.stdout.take().expect("Missing C# stdout.");

    tauri::Builder::default()
        .manage(Mutex::new(Backend {
            child,
            input,
            output: BufReader::new(output),
        }))
        .invoke_handler(tauri::generate_handler![animal_request])
        .run(tauri::generate_context!())
        .expect("Could not run Tauri.");
}