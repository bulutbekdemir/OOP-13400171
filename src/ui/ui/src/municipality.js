const { invoke } = window.__TAURI__.core;
const result = document.querySelector("#result");
let nextRequestId = 1;

async function send(action, fields = {}) {
  const request = { id: String(nextRequestId++), action, ...fields };
  const reply = await invoke("municipality_request", { request });

  if (!reply.ok) {
    throw new Error(reply.error || "The request failed.");
  }

  return reply.data;
}

async function showResult(action) {
  try {
    result.textContent = await action();
  } catch (error) {
    result.textContent = error instanceof Error ? error.message : String(error);
  }
}

const vehicleList = document.querySelector("#vehicles");
const addForm = document.querySelector("#add-vehicle");
const boardButton = document.querySelector("#board");
const chargeButton = document.querySelector("#charge");

function addVehicleOption(vehicle) {
  const label = `${vehicle.type} ${vehicle.routeNumber} (${vehicle.capacity} seats)`;
  vehicleList.add(new Option(label, vehicle.id));
}

addForm.addEventListener("submit", (event) => {
  event.preventDefault();

  showResult(async () => {
    const vehicle = await send("create", {
      type: document.querySelector("#type").value,
      routeNumber: document.querySelector("#route").value.trim(),
      capacity: Number(document.querySelector("#capacity").value),
    });

    addVehicleOption(vehicle);
    vehicleList.value = vehicle.id;

    return `Added ${vehicle.type} ${vehicle.routeNumber}.`;
  });
});

async function runVehicleAction(action) {
  const targetId = vehicleList.value;
  if (!targetId) return "Select a vehicle first.";

  const data = await send(action, { targetId });
  return data.message;
}

boardButton.addEventListener("click", () => {
  showResult(() => runVehicleAction("board"));
});

chargeButton.addEventListener("click", () => {
  showResult(() => runVehicleAction("charge"));
});

const actionButtons = [addForm.querySelector('button[type="submit"]'), boardButton, chargeButton];
for (const button of actionButtons) {
  button.disabled = true;
}

try {
  await showResult(async () => {
    const vehicles = await send("list");
    for (const vehicle of vehicles) {
      addVehicleOption(vehicle);
    }
    return "";
  });
} finally {
  for (const button of actionButtons) {
    button.disabled = false;
  }
}
