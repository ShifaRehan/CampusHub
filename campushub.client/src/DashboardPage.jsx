import { getSummary } from "./api";
import { useApi } from "./useApi";

export default function DashboardPage() {
    const { data, loading, error } = useApi(getSummary);

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="error">Error: {error}</p>;

    const cards = [
        { label: "Students", value: data.students },
        { label: "Courses", value: data.courses },
        { label: "Employees", value: data.employees },
        { label: "Fee Defaulters", value: data.defaulters },
    ];

    return (
        <div>
            <h2>Dashboard</h2>
            <div className="cards">
                {cards.map((c) => (
                    <div className="card" key={c.label}>
                        <div className="num">{c.value}</div>
                        <div>{c.label}</div>
                    </div>
                ))}
            </div>
        </div>
    );
}