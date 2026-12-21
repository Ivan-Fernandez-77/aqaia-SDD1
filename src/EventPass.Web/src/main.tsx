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

const activityDetails: Record<string, {
  category: string;
  description: string;
  duration: string;
  art: "yoga" | "english" | "tech";
}> = {
  Yoga: {
    category: "Move & recharge",
    description: "Reset your body and clear your mind with a gentle movement break.",
    duration: "45 minutes",
    art: "yoga",
  },
  English: {
    category: "Learn & grow",
    description: "Build confidence speaking English with your colleagues.",
    duration: "60 minutes",
    art: "english",
  },
  "Tech Q&A": {
    category: "Share & connect",
    description: "Bring a technical question and work through it together.",
    duration: "45 minutes",
    art: "tech",
  },
};

function CalendarIcon() {
  return (
    <svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.65" aria-hidden="true">
      <rect x="4" y="5" width="16" height="15" rx="3" />
      <path d="M8 3v4m8-4v4M4 10h16" />
    </svg>
  );
}

function ClockIcon() {
  return (
    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.65" aria-hidden="true">
      <circle cx="12" cy="12" r="8" />
      <path d="M12 7v5l3 2" />
    </svg>
  );
}

function PeopleIcon() {
  return (
    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.65" aria-hidden="true">
      <circle cx="9" cy="8" r="3" />
      <path d="M3 20v-2a6 6 0 0 1 12 0v2m1-15a3 3 0 0 1 0 6m2 3a5 5 0 0 1 3 4v2" />
    </svg>
  );
}

function RefreshIcon() {
  return (
    <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.65" aria-hidden="true">
      <path d="M20 7v5h-5M4 17v-5h5" />
      <path d="M6 7a7 7 0 0 1 12-1l2 3M4 15l2 3a7 7 0 0 0 12-1" />
    </svg>
  );
}

function ActivityArtwork({ art }: { art: "yoga" | "english" | "tech" }) {
  if (art === "yoga") {
    return (
      <svg viewBox="0 0 270 160" fill="none" aria-hidden="true">
        <ellipse cx="133" cy="139" rx="81" ry="8" fill="#c7e4d6" />
        <path d="M52 135h164" stroke="#7ca997" strokeWidth="6" strokeLinecap="round" />
        <circle cx="135" cy="40" r="14" fill="#e4ae96" />
        <path d="M121 38c-2-20 29-24 29 0l-8-5-18 7" fill="#4a3755" />
        <path d="M120 59q15-8 29 0l13 45h-56Z" fill="#7f63c2" />
        <path d="m118 67-22 29-26-13m80-16 20 29 25-13" stroke="#e4ae96" strokeWidth="10" strokeLinecap="round" />
        <path d="M119 106q-69 10-24 24h79q40-14-27-24" fill="#443853" />
        <path d="M206 119v-29m0 12q-21-22-14 4m15 5q20-19 13-28" stroke="#75a98a" strokeWidth="4" fill="none" />
      </svg>
    );
  }

  if (art === "english") {
    return (
      <svg viewBox="0 0 270 160" fill="none" aria-hidden="true">
        <ellipse cx="132" cy="141" rx="83" ry="7" fill="#dfd2f4" />
        <rect x="60" y="40" width="70" height="80" rx="9" fill="#ab8ee3" transform="rotate(-10 60 40)" />
        <path d="m71 60 38-7m-36 19 33-6m-30 18 23-4" stroke="#eee6ff" strokeWidth="4" strokeLinecap="round" />
        <path d="M112 84q27-15 47 0v54q-22-12-47 0Z" fill="#fff" />
        <path d="M159 84q22-15 47 0v54q-25-12-47 0Z" fill="#d1bff0" />
        <rect x="147" y="23" width="61" height="38" rx="13" fill="#8560d5" />
        <text x="162" y="48" fontSize="19" fontWeight="700" fontFamily="system-ui" fill="white">Hi!</text>
      </svg>
    );
  }

  return (
    <svg viewBox="0 0 270 160" fill="none" aria-hidden="true">
      <ellipse cx="135" cy="141" rx="89" ry="7" fill="#f1d7c8" />
      <rect x="70" y="58" width="115" height="72" rx="8" fill="#705487" />
      <rect x="77" y="65" width="101" height="56" rx="4" fill="#eee5f5" />
      <path d="m110 81-12 10 12 10m32-20 12 10-12 10m-14-25-6 30" stroke="#9b77bf" strokeWidth="4" fill="none" strokeLinecap="round" />
      <rect x="163" y="23" width="59" height="36" rx="12" fill="#e79c85" />
      <circle cx="179" cy="41" r="3" fill="white" />
      <circle cx="191" cy="41" r="3" fill="white" />
      <circle cx="203" cy="41" r="3" fill="white" />
    </svg>
  );
}

function availabilityLabel(session: CatalogueSession) {
  const spotsLeft = session.capacityLimit - session.registrationCount;
  if (spotsLeft === 0) return "Full · 10/10";
  if (spotsLeft === 1) return "1 spot left";
  return `${spotsLeft} spots left`;
}

function App() {
  const [activities, setActivities] = useState<CatalogueActivity[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const loadActivities = () => {
    setLoading(true);
    setError("");
    fetch("/api/catalogue")
      .then((response) => {
        if (!response.ok) throw new Error("Unable to load activities");
        return response.json();
      })
      .then((catalogue: CatalogueActivity[]) => setActivities(catalogue))
      .catch(() => setError("Unable to load activities"))
      .finally(() => setLoading(false));
  };

  useEffect(loadActivities, []);

  return (
    <>
      <a className="skip" href="#main">Skip to content</a>
      <header className="topbar">
        <div className="container topbar-inner">
          <a className="brand" href="/" aria-label="EventPass home">
            <span className="brand-mark" aria-hidden="true">
              <svg width="23" height="23" viewBox="0 0 24 24" fill="none">
                <path d="M6 5h13M6 12h10M6 19h13" stroke="currentColor" strokeWidth="3" strokeLinecap="round" />
              </svg>
            </span>
            EventPass<span className="brand-dot">.</span>
          </a>
          <div className="top-right">
            <a className="nav-link" href="/">Activities</a>
            <span className="time-zone">Europe/Madrid</span>
            <span className="demo-tag">Demo</span>
          </div>
        </div>
      </header>

      <main id="main" className="container" tabIndex={-1}>
        <div className="intro-row">
          <div>
            <div className="eyebrow">Learn. Move. Connect.</div>
            <h1>A little time for you<span className="brand-dot">.</span></h1>
            <p>Good things happen when we make time for them.</p>
          </div>
          <div className="weekly-badge">
            <CalendarIcon />
            <span>3 activities · Every week</span>
          </div>
        </div>

        <div className="info-line">
          <span className="left">
            <span aria-hidden="true">ⓘ</span>
            <span>Bookings stay on the list until someone removes them.</span>
          </span>
          <button className="refresh" type="button" onClick={loadActivities} aria-label="Refresh availability">
            <RefreshIcon />
            <span>Refresh</span>
          </button>
        </div>

        {loading && <p className="loading">Loading activities.</p>}
        {error && <p className="banner-error" role="alert">{error}</p>}

        {!loading && !error && (
          <section className="activity-grid" aria-label="Activities">
            {activities.map((activity) => {
              const details = activityDetails[activity.name] ?? {
                category: activity.fixedDisplayContent,
                description: activity.fixedDisplayContent,
                duration: "Session",
                art: "yoga" as const,
              };
              return (
                <article className="card activity" key={activity.id}>
                  <div className={`art ${details.art}`}>
                    <span className="art-label">{details.category}</span>
                    <ActivityArtwork art={details.art} />
                  </div>
                  <div className="activity-body">
                    <h2>{activity.name}</h2>
                    <p className="description">{details.description}</p>
                    <div className="meta">
                      <span><ClockIcon />{details.duration}</span>
                      <span><PeopleIcon />10 spots / session</span>
                    </div>
                    <div className="session-list">
                      {activity.sessions.map((session) => {
                        const spotsLeft = session.capacityLimit - session.registrationCount;
                        return (
                          <div className="session-row" key={session.id}>
                            <div>
                              <div className="session-day">
                                {session.weekday}
                                <span className="session-time">{session.startTime}</span>
                              </div>
                              <div className={`availability ${spotsLeft === 0 ? "full" : spotsLeft === 1 ? "last" : ""}`}>
                                <i className="dot" />
                                {availabilityLabel(session)}
                              </div>
                            </div>
                            <button
                              className="btn btn-primary btn-sm"
                              type="button"
                              disabled={spotsLeft === 0}
                              aria-label={spotsLeft === 0 ? "Session full" : `Book ${activity.name} ${session.weekday} ${session.startTime}`}
                            >
                              {spotsLeft === 0 ? "Full" : "Book"}
                            </button>
                          </div>
                        );
                      })}
                    </div>
                    <div className="activity-bottom">
                      <a className="view-link" href={`/activities/${activity.name.toLowerCase().replaceAll(" ", "-")}`}>
                        View activity
                        <span aria-hidden="true">→</span>
                      </a>
                    </div>
                  </div>
                </article>
              );
            })}
          </section>
        )}
      </main>

      <footer className="footer">
        <div className="container footer-inner">
          <span><strong>EventPass</strong> · A little time for you.</span>
          <span>Interactive UI prototype · Fictional data · Saved in this browser only</span>
        </div>
      </footer>
    </>
  );
}

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);
