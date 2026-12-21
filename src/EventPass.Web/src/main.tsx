import { StrictMode, useEffect, useState } from "react";
import { createRoot } from "react-dom/client";
import "bootstrap/dist/css/bootstrap.min.css";
import "./styles.css";

interface CatalogueSession {
  id: string;
  weekday: string;
  startTime: string;
  capacityLimit: number;
  registrationCount: number;
}

interface CatalogueActivity {
  id: string;
  name: string;
  fixedDisplayContent: string;
  sessions: CatalogueSession[];
}

function App() {
  const [activities, setActivities] = useState<CatalogueActivity[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    fetch("/api/catalogue")
      .then((response) => {
        if (!response.ok) {
          throw new Error("Unable to load activities");
        }
        return response.json();
      })
      .then((catalogue: CatalogueActivity[]) => setActivities(catalogue))
      .catch(() => setError("Unable to load activities"))
      .finally(() => setLoading(false));
  }, []);

  return (
    <main className="container py-4">
      <h1>EventPass</h1>
      {loading && <p>Loading activities.</p>}
      {error && <p role="alert">{error}</p>}
      {!loading && !error && (
        <section className="row g-3" aria-label="Activities">
          {activities.map((activity) => (
            <article className="col-12 col-md-4" key={activity.id}>
              <div className="card h-100">
                <div className="card-body">
                  <h2 className="h4">{activity.name}</h2>
                  <p>{activity.fixedDisplayContent}</p>
                  <ul className="list-unstyled">
                    {activity.sessions.map((session) => (
                      <li key={session.id} className="mb-2">
                        {session.weekday} {session.startTime} ·{" "}
                        {session.capacityLimit - session.registrationCount} spots left
                      </li>
                    ))}
                  </ul>
                </div>
              </div>
            </article>
          ))}
        </section>
      )}
    </main>
  );
}

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);
