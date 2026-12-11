import { BrowserRouter, Routes, Route, NavLink, Navigate } from "react-router-dom";
import { AuthProvider, useAuth } from "./AuthContext";
import LoginPage from "./LoginPage";
import DashboardPage from "./DashboardPage";
import StudentsPage from "./StudentsPage";
import CoursesPage from "./CoursesPage";
import TimetablePage from "./TimetablePage";
import DefaultersPage from "./DefaultersPage";
import RegisterStudentPage from "./RegisterStudentPage";
import EnrollPage from "./EnrollPage";
import PaymentPage from "./PaymentPage";

// roles: null ka matlab har login wala dekh sakta hai
const pages = [
    { path: "/", label: "Dashboard", element: <DashboardPage />, roles: null, end: true },
    { path: "/students", label: "Students", element: <StudentsPage />, roles: ["Admin", "Registrar", "Teacher"] },
    { path: "/courses", label: "Courses", element: <CoursesPage />, roles: null },
    { path: "/timetable", label: "Timetable", element: <TimetablePage />, roles: null },
    { path: "/defaulters", label: "Fee Defaulters", element: <DefaultersPage />, roles: ["Admin", "Accountant"] },
    { path: "/register", label: "Register", element: <RegisterStudentPage />, roles: ["Admin", "Registrar"] },
    { path: "/enroll", label: "Enroll", element: <EnrollPage />, roles: ["Admin", "Registrar"] },
    { path: "/payment", label: "Payment", element: <PaymentPage />, roles: ["Admin", "Accountant"] },
];

const canSee = (page, user) =>
    !page.roles || user.roles.some((r) => page.roles.includes(r));

function Shell() {
    const { user, loading, logout } = useAuth();

    if (loading) return <p style={{ padding: 20 }}>Loading...</p>;
    if (!user) return <LoginPage />;

    const visible = pages.filter((p) => canSee(p, user));

    return (
        <BrowserRouter>
            <nav className="navbar">
                <h1>CampusHub</h1>
                {visible.map((p) => (
                    <NavLink key={p.path} to={p.path} end={p.end}>
                        {p.label}
                    </NavLink>
                ))}
                <span className="spacer" />
                <span className="user">
                    {user.fullName} ({user.roles.join(", ")})
                </span>
                <button className="logout" onClick={logout}>Logout</button>
            </nav>

            <div className="container">
                <Routes>
                    {visible.map((p) => (
                        <Route key={p.path} path={p.path} element={p.element} />
                    ))}
                    <Route path="*" element={<Navigate to="/" replace />} />
                </Routes>
            </div>
        </BrowserRouter>
    );
}

export default function App() {
    return (
        <AuthProvider>
            <Shell />
        </AuthProvider>
    );
}