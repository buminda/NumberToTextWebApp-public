const input = document.getElementById("input");
const output = document.getElementById("output");
const error = document.getElementById("error");
const convertBtn = document.getElementById("convertBtn");
const clearBtn = document.getElementById("clearBtn");

function setError(msg) {
  error.textContent = msg || "";
}

async function convert() {
  setError("");
  output.value = "";

  const value = input.value;

  try {
    const res = await fetch("/api/number-to-text", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ input: value })
    });

    const data = await res.json();

    if (!res.ok || !data.ok) {
      setError(data.error || "Conversion failed.");
      return;
    }

    output.value = data.output;
  } catch (e) {
    setError("Network or server error.");
  }
}

convertBtn.addEventListener("click", convert);

clearBtn.addEventListener("click", () => {
  input.value = "";
  output.value = "";
  setError("");
  input.focus();
});

// Allow Enter key to convert
input.addEventListener("keydown", (e) => {
  if (e.key === "Enter") convert();
});