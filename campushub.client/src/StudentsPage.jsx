import { useEffect, useState } from "react";
import { getStudents } from "./api";

export default function StudentsPage() {
    const [students, setStudents] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        getStudents()
            .then(setStudents)
            .catch((err) => setError(err.message))
            .finally(() => setLoading(false));
    }, []);

    if (loading) return <p>Loading...</p>;
    if (error) return <p style={{ color: "red" }}>Error: {error}</p>;

    return (
        <div>
            <h2>Students</h2>
            <table>
                <thead>
                    <tr>
                        <th>Roll Number</th>
                        <th>Name</th>
                        <th>Program</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    {students.map((s) => (
                        <tr key={s.studentId}>
                            <td>{s.rollNumber}</td>
                            <td>{s.name}</td>
                            <td>{s.program}</td>
                            <td>{s.status}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}