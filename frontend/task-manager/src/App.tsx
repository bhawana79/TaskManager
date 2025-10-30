import { useEffect, useState } from "react";
import axios from "axios";


type Todo = { id: number; description: string; isCompleted: boolean; createdAt: string };

function App() {
  const [tasks, setTasks] = useState<Todo[]>([]);
  const [desc, setDesc] = useState("");

  const load = async () => {
    const res = await axios.get<Todo[]>("/api/tasks");
    setTasks(res.data);
  };

  useEffect(() => { load(); }, []);

  const addTask = async () => {
    if (!desc.trim()) return;
    await axios.post("/api/tasks", { description: desc });
    setDesc("");
    load();
  };

  const toggle = async (id: number) => {
    await axios.put(`/api/tasks/${id}/toggle`);
    load();
  };

  const remove = async (id: number) => {
    await axios.delete(`/api/tasks/${id}`);
    load();
  };

  return (
    <div style={{ maxWidth: 700, margin: "2rem auto", padding: "1rem" }}>
      <h2>Task Manager</h2>
      <div>
        <input value={desc} onChange={(e) => setDesc(e.target.value)} placeholder="New task" />
        <button onClick={addTask}>Add</button>
      </div>
      <ul>
        {tasks.map(t => (
          <li key={t.id}>
            <input type="checkbox" checked={t.isCompleted} onChange={() => toggle(t.id)} />
            <span style={{ textDecoration: t.isCompleted ? "line-through" : undefined, marginLeft: 8 }}>{t.description}</span>
            <button onClick={() => remove(t.id)} style={{ marginLeft: 8 }}>Delete</button>
          </li>
        ))}
      </ul>
    </div>
  );
}

export default App;
