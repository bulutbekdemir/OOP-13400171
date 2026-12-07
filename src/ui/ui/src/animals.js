const { invoke } = window.__TAURI__.core;

const animalList = document.querySelector("#animals");
const result = document.querySelector("#result");
let nextRequestId = 1;

async function send(action, fields = {}) {
  const request = {
    id: String(nextRequestId++),
    action,
    ...fields,
  };

  const reply = await invoke("animal_request", { request });

  if (!reply.ok) {
    throw new Error(reply.error || "The request failed.");
  }

  return reply.data;
}

async function refreshAnimals(selectedId) {
  const animals = await send("list");
  animalList.replaceChildren();

  for (const animal of animals) {
    const option = new Option(`${animal.name} (${animal.type})`, animal.id);
    animalList.add(option);
  }

  if (selectedId) {
    animalList.value = selectedId;
  }
}

async function showResult(action) {
  try {
    result.textContent = await action();
  } catch (error) {
    result.textContent = error.message || String(error);
  }
}

document.querySelector("#add-animal").addEventListener("submit", (event) => {
  event.preventDefault();

  showResult(async () => {
    const animal = await send("create", {
      type: document.querySelector("#type").value,
      name: document.querySelector("#name").value.trim(),
      sound: document.querySelector("#sound").value.trim() || null,
      rabiesVaccinated: document.querySelector("#vaccinated").checked,
    });

    await refreshAnimals(animal.id);
    return `Added ${animal.name}.`;
  });
});

document.querySelector("#speak").addEventListener("click", () => {
  showResult(async () => {
    const targetId = animalList.value;
    if (!targetId) return "Select an animal first.";

    const data = await send("speak", { targetId });
    return data.message;
  });
});

document.querySelector("#check").addEventListener("click", () => {
  showResult(async () => {
    const targetId = animalList.value;
    if (!targetId) return "Select an animal first.";

    const plan = document.querySelector("#plan").value;
    const fields = { targetId };

    if (plan !== "") {
      fields.isGonna = plan === "yes";
    }

    const data = await send("check_rabies", fields);
    return data.status;
  });
});

showResult(async () => {
  await refreshAnimals();
  return "";
});src/ui/ui/src/animals.js