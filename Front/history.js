async function loadHistory() {
  const response = await fetch("http://localhost:5052/history");
  const data = await response.json();

  const tbody = document.querySelector("#historyTable tbody");
  tbody.innerHTML = "";

  data.forEach(record => {
    let result = {};
    try { result = JSON.parse(record.resultado); } catch {}

    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${record.nombre}</td>
      <td>${new Date(record.fecha).toLocaleString()}</td>
      <td>${record.totalCalories}</td>
      <td>${record.totalWeight}</td>
      <td>
        <button class="btn btn-info btn-sm" onclick="viewDetail(${record.id})">👁️ Ver</button>
        <button class="btn btn-danger btn-sm" onclick="deleteRecord(${record.id})">❌</button>
      </td>
    `;
    tbody.appendChild(row);
  });
}
async function viewDetail(id) {
  const response = await fetch(`http://localhost:5052/history/${id}`);
  if (!response.ok) return alert("Registro no encontrado");
  const record = await response.json();

  let result = {};
  try { result = JSON.parse(record.resultado); } catch {}

  let html = `
    <p><b>Nombre:</b> ${record.nombre}</p>
    <p><b>Fecha:</b> ${new Date(record.fecha).toLocaleString()}</p>
    <p><b>Calorías mínimas requeridas:</b> ${record.cmin}</p>
    <p><b>Peso máximo permitido:</b> ${record.wmax}</p>
    <p><b>Total Calorías:</b> ${record.totalCalories}</p>
    <p><b>Total Peso:</b> ${record.totalWeight}</p>
    <p><b>Mensaje:</b> ${result.message ?? "N/A"}</p>
  `;

  if (result.chosenItems && result.chosenItems.length > 0) {
    html += "<h6>Items elegidos:</h6><ul>";
    result.chosenItems.forEach(i => {
      html += `<li>${i.id} - Peso: ${i.weight}, Calorías: ${i.calories}</li>`;
    });
    html += "</ul>";
  }

  document.getElementById("detailContent").innerHTML = html;
  new bootstrap.Modal(document.getElementById("detailModal")).show();
}

async function deleteRecord(id) {
  if (!confirm("¿Seguro que deseas eliminar este registro?")) return;
  await fetch(`http://localhost:5052/history/${id}`, { method: "DELETE" });
  loadHistory();
}
loadHistory();
