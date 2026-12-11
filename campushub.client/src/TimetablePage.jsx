import { getTimetable } from "./api";
import { useApi } from "./useApi";

const hhmm = (t) => String(t).slice(0, 5);

export default function TimetablePage() {
    const { data, loading, error } = useApi(getTimetable);

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="error">Error: {error}</p>;

    return (
        <div>
            <h2>Class Timetable</h2>
            <table>
                <thead>
                    <tr>
                        <th>Day</th>
                        <th>Time</th>
                        <th>Course</th>
                        <th>Instructor</th>
                        <th>Room</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((r, i) => (
                        <tr key={i}>
                            <td>{r.dayOfWeek}</td>
                            <td>{hhmm(r.startTime)} - {hhmm(r.endTime)}</td>
                            <td>{r.code} - {r.title}</td>
                            <td>{r.instructor}</td>
                            <td>{r.building}, {r.roomNo}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}