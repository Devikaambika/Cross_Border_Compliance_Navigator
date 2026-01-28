import { useState } from "react";
import "./App.css";

function App() {
  const [action, setAction] = useState("");
  const [source, setSource] = useState("");
  const [destination, setDestination] = useState("");
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);

  const checkCompliance = async () => {
    setLoading(true);
    setResult(null);

    try {
      const res = await fetch("https://localhost:44306/api/compliance/action", {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify({
          actionName: action,
          country: destination
        })
      });

      const data = await res.json();

      if (!res.ok) {
        setResult({
          status: "violation",
          message: data.message,
          rule: data.rule
        });
      } else {
        setResult({
          status: "ok",
          message: data.message
        });
      }
    } catch (err) {
      setResult({
        status: "error",
        message: "Backend not reachable"
      });
    }

    setLoading(false);
  };

  return (
    <div className="container">
      <h1>🌍 Cross-Border Compliance Navigator</h1>
      <p className="subtitle">
        Agentic AI system that validates cross-border business actions in real time
      </p>

      <section className="card">
        <h2>🔄 Business Action Flow</h2>

        <label>Business Action</label>
        <input
          placeholder="e.g. Hire Employee / Share Customer Data"
          value={action}
          onChange={(e) => setAction(e.target.value)}
        />

        <div className="row">
          <div>
            <label>Source Country</label>
            <select value={source} onChange={(e) => setSource(e.target.value)}>
              <option value="">Select</option>
              <option>India</option>
              <option>USA</option>
              <option>Germany</option>
            </select>
          </div>

          <div className="arrow">➡️</div>

          <div>
            <label>Destination Country</label>
            <select
              value={destination}
              onChange={(e) => setDestination(e.target.value)}
            >
              <option value="">Select</option>
              <option>India</option>
              <option>USA</option>
              <option>Germany</option>
            </select>
          </div>
        </div>

        <button
          onClick={checkCompliance}
          disabled={loading || !action || !destination}
        >
          {loading ? "🧠 Agent Checking..." : "Check Compliance"}
        </button>
      </section>

      {result && (
        <section
          className={`result ${
            result.status === "ok"
              ? "success"
              : result.status === "violation"
              ? "danger"
              : "error"
          }`}
        >
          {result.status === "ok" && (
            <>
              <h3>✅ Action Allowed</h3>
              <p>{result.message}</p>
            </>
          )}

          {result.status === "violation" && (
            <>
              <h3>🚨 Compliance Violation</h3>
              <p>{result.message}</p>
              <p>
                <b>Rule:</b> {result.rule}
              </p>
            </>
          )}

          {result.status === "error" && (
            <>
              <h3>⚠️ System Error</h3>
              <p>{result.message}</p>
            </>
          )}
        </section>
      )}
    </div>
  );
}

export default App;
