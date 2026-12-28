const $ = selector => document.querySelector(selector);
const board = $(".board");
const spinButton = $(".spin-button");
const svgNs = "http://www.w3.org/2000/svg";
const names = {
  A: "Bobber", B: "Fishing rod", C: "Dragonfly", D: "Tackle box", E: "Fish",
  F: "Ace", G: "King", H: "Queen", I: "Jack", J: "Ten", W: "Fisher", O: "Scatter"
};
const amount = new Intl.NumberFormat("en-US", { maximumFractionDigits: 2 });
const balanceFormat = new Intl.NumberFormat("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const percent = new Intl.NumberFormat("en-US", { style: "percent", maximumFractionDigits: 2 });
const imagePath = key => `symbols/${key}.png`;
const label = value => `${amount.format(value)}×`;
let demo, round, selected, timer;
let completed = 0;
let winnings = 0;
let balance = 1000;

function element(tag, text, className) {
  const node = document.createElement(tag);
  if (text != null) node.textContent = text;
  if (className) node.className = className;
  return node;
}

function sprite(key, alt) {
  const image = new Image();
  image.src = imagePath(key);
  image.alt = alt;
  image.draggable = false;
  return image;
}

function renderPaytable() {
  const header = element("tr");
  for (const column of ["Symbol", ...demo.paytableLengths]) {
    const cell = element("th", column);
    cell.scope = "col";
    header.append(cell);
  }
  $("#paytable thead").append(header);
  for (const { symbolId, image, pays } of demo.paytable) {
    const row = element("tr");
    const heading = element("th");
    heading.scope = "row";
    heading.append(sprite(image, ""), names[symbolId]);
    row.append(heading);
    for (const length of demo.paytableLengths) {
      row.append(element("td", pays[length] == null ? "—" : label(pays[length])));
    }
    $("#paytable tbody").append(row);
  }
}

function points(cells) {
  return cells.map(id => `${id % 5 * 100 + 50},${Math.floor(id / 5) * 100 + 50}`).join(" ");
}

function renderLines() {
  const wins = round.lines.filter(line => line.combination);
  const visible = selected ? [selected] : wins;
  const paidCells = new Set(visible.flatMap(line => line.cells.slice(0, line.matchLength)));
  const cells = board.querySelectorAll(".cell");
  cells.forEach((cell, index) => cell.classList.toggle("winner", paidCells.has(index)));
  board.querySelector(".line-path")?.remove();
  if (visible.length) {
    const path = document.createElementNS(svgNs, "svg");
    path.setAttribute("class", "line-path");
    path.setAttribute("viewBox", "0 0 500 300");
    path.setAttribute("preserveAspectRatio", "none");
    path.setAttribute("aria-hidden", "true");
    for (const line of visible) {
      for (const [style, cells] of [["full-path", line.cells], ["paid-path", line.cells.slice(0, line.matchLength)]]) {
        const segment = document.createElementNS(svgNs, "polyline");
        segment.setAttribute("class", style);
        segment.setAttribute("points", points(cells));
        path.append(segment);
      }
    }
    board.append(path);
  }
  $("#line-detail").textContent = selected
    ? `Line ${selected.number} · ${selected.combination} · ${label(selected.win)}`
    : wins.length ? `All wins · ${wins.length}` : "";
  $(".line-buttons").querySelectorAll("button").forEach((button, index) => {
    button.setAttribute("aria-pressed", String(selected === round.lines[index]));
  });
}

function renderRound() {
  board.replaceChildren(...round.symbols.map(symbol => {
    const cell = element("div", null, symbol.id === "O" ? "cell scatter" : "cell");
    cell.append(sprite(symbol.image, names[symbol.id]));
    if (symbol.prize != null) cell.append(element("span", label(symbol.prize), "fish-prize"));
    return cell;
  }));
  $(".line-buttons").replaceChildren(...round.lines.map(line => {
    const button = element("button", line.number, line.combination ? "line-button hit" : "line-button");
    button.type = "button";
    button.disabled = !line.combination;
    button.setAttribute("aria-label", line.combination
      ? `Line ${line.number}, ${line.combination}, win ${label(line.win)}`
      : `Line ${line.number}, no win`);
    button.addEventListener("click", () => {
      clearTimeout(timer);
      selected = line;
      renderLines();
    });
    return button;
  }));
  $(".bonus").classList.toggle("active", !!round.bonus);
  $("#bonus-value").textContent = round.bonus ?? "—";
  $("#round-win").textContent = label(round.win);
  $("#demo-balance").textContent = balanceFormat.format(balance);
  $("#spin-count").textContent = completed;
  $("#session-rtp").textContent = completed ? percent.format(winnings / completed) : "—";
  renderLines();
}

spinButton.addEventListener("click", async () => {
  clearTimeout(timer);
  spinButton.disabled = true;
  spinButton.textContent = "Spinning…";
  board.classList.add("spinning");
  board.setAttribute("aria-busy", "true");
  $(".line-buttons").querySelectorAll("button").forEach(button => { button.disabled = true; });
  board.querySelector(".line-path")?.remove();
  await new Promise(resolve => setTimeout(resolve, 220));
  round = demo.spins[completed % demo.spins.length];
  completed++;
  winnings += round.win;
  balance = 1000 - completed + winnings;
  selected = null;
  renderRound();
  board.classList.remove("spinning");
  board.setAttribute("aria-busy", "false");
  spinButton.disabled = balance < 1;
  spinButton.textContent = balance < 1 ? "Session ended" : "Spin";

  const wins = round.lines.filter(line => line.combination);
  if (wins.length > 1) {
    let index = 0;
    const next = () => {
      selected = wins[index];
      index = (index + 1) % wins.length;
      renderLines();
      timer = setTimeout(next, 1100);
    };
    timer = setTimeout(next, 1300);
  }
});

async function startReplay() {
  try {
    const response = await fetch("demo.json");
    if (!response.ok) throw new Error(`Demo replay returned HTTP ${response.status}`);
    demo = await response.json();
    const keys = new Set(demo.paytable.map(row => row.image));
    for (const spin of [demo.initial, ...demo.spins]) {
      for (const symbol of spin.symbols) keys.add(symbol.image);
    }
    const images = [...keys].map(key => sprite(key, ""));
    let loaded = 0;
    await Promise.all(images.map(async image => {
      await image.decode();
      $("#loading").textContent = `Loading symbols ${++loaded}/${images.length}…`;
    }));
    round = demo.initial;
    renderPaytable();
    renderRound();
    spinButton.disabled = false;
    $("#loading").hidden = true;
    $("main").hidden = false;
  } catch (error) {
    $("#loading").textContent = "Could not load Basswater. Reload to try again.";
    console.error(error);
  }
}

startReplay();
