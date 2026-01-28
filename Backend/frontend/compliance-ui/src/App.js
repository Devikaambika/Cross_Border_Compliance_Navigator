import React, { useState } from "react";

function App() {
  const [actionName, setActionName] = useState("");
  const [country, setCountry] = useState("");
  const [result, setResult] = useState(null);

  const checkCompliance = async () => {
    const response = await fetch("https://localhost:44306/api/compliance/action", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        actionName,
        country
      })
    });

    const data = await response.json();
    setResult(data);
  };

  return (
    <div style={styles.container}>
      <div style={styles.card}>
        <h2>🌍 Compliance Navigator</h2>

        <input
          style={styles.input}
          placeholder="Business Action (eg: Hire Employee)"
          value={actionName}
          onChange={(e) => setActionName(e.target.value)}
        />

        <input
          style={styles.input}
          placeholder="Country (eg: India)"
          value={country}
          onChange={(e) => setCountry(e.target.value)}
        />

        <button style={styles.button} onClick={checkCompliance}>
          Check Compliance
        </button>

        {result && (
          <div
            style={{
              marginTop: 20,
              color: result.rule ? "red" : "green",
              fontWeight: "bold"
            }}
          >
            {result.message}
            {result.rule && <div>⚠ Rule: {result.rule}</div>}
          </div>
        )}
      </div>
    </div>
  );
}

const styles = {
  container: {
    height: "100vh",
    background: "linear-gradient(135deg,#667eea,#764ba2)",
    display: "flex",
    justifyContent: "center",
    alignItems: "center"
  },
  card: {
    background: "white",
    padding: 30,
    borderRadius: 12,
    width: 350,
    textAlign: "center",
    boxShadow: "0 10px 30px rgba(0,0,0,0.2)"
  },
  input: {
    width: "100%",
    padding: 10,
    marginTop: 10,
    borderRadius: 6,
    border: "1px solid #ccc"
  },
  button: {
    marginTop: 20,
    width: "100%",
    padding: 12,
    backgroundColor: "#667eea",
    color: "white",
    border: "none",
    borderRadius: 6,
    cursor: "pointer",
    fontSize: 16
  }
};

export default App;
