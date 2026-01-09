import { useState } from 'react'
import { useEffect } from 'react'
import './App.css'

export default function App() {
  const [status, setStatus] = useState("loading...");

  useEffect(() => {
    fetch("http://localhost:5000/health")
      .then(r => r.json())
      .then(d => setStatus(d.status))
      .catch(() => setStatus("api unreachable"));
  }, []);

  return (
    <main style={{ padding: 24, fontFamily: "system-ui" }}>
      <h1>ArchLens</h1>
      <p>API health: {status}</p>
    </main>
  );
}
