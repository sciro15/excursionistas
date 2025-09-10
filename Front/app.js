let itemId = 1;

function addItem(peso = "", calorias = "") {
  const tbody = document.querySelector("#ItemTable tbody");

  const row = document.createElement("tr");
  row.innerHTML = `
    <td>E${itemId}</td>
    <td><input type="number" class="form-control peso" placeholder="Peso" value="${peso}"></td>
    <td><input type="number" class="form-control calorias" placeholder="Calorías" value="${calorias}"></td>
    <td><button class="btn btn-danger btn-sm" onclick="removeRow(this)">❌</button></td>
  `;
  tbody.appendChild(row);
  itemId++;
}

function removeRow(button) {
  button.closest("tr").remove();
}

async function solve() {
  const nombre = document.getElementById("Nombre").value.trim();
  const Cmin = parseInt(document.getElementById("Cmin").value) || 0;
  const Wmax = parseInt(document.getElementById("Wmax").value) || 0;

  if (!nombre) {
    document.getElementById("output").innerHTML = "<p class='text-danger'>⚠️ Debes ingresar tu nombre.</p>";
    return;
  }

  const rows = document.querySelectorAll("#ItemTable tbody tr");
  const itemList = [];

  rows.forEach(r => {
    const id = r.cells[0].textContent; 
    const peso = parseInt(r.querySelector(".peso").value) || 0;
    const calorias = parseInt(r.querySelector(".calorias").value) || 0;
    if (peso > 0 && calorias > 0) itemList.push({ id, weight: peso, calories: calorias });
  });

  if (itemList.length === 0) {
    document.getElementById("output").innerHTML = "<p class='text-danger'>⚠️ Debes agregar al menos un ítem válido.</p>";
    return;
  }

  try {
    const response = await fetch("http://localhost:5052/solve", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        Nombre: nombre,
        Cmin: Cmin,
        Wmax: Wmax,
        Item: itemList
      })
    });

    const result = await response.json();

    let html = `
      <p><b>Calorías Totales:</b> ${result.totalCalories}</p>
      <p><b>Peso Total:</b> ${result.totalWeight}</p>
      <p><b>Mensaje:</b> ${result.message}</p>
    `;

    if (result.chosenItems && result.chosenItems.length > 0) {
      html += "<h5>Items Seleccionados:</h5><ul>";
      result.chosenItems.forEach(it => {
        html += `<li>${it.id} - Peso: ${it.weight}, Calorías: ${it.calories}</li>`;
      });
      html += "</ul>";
    }

    document.getElementById("output").innerHTML = html;

  } catch (error) {
    document.getElementById("output").innerHTML = "<p class='text-danger'>❌ Error al conectar con el servidor.</p>";
    console.error(error);
  }
}
