import { getCourses } from "./api";
import { useApi } from "./useApi";

export default function CoursesPage() {
    const { data, loading, error } = useApi(getCourses);

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="error">Error: {error}</p>;

    return (
        <div>
            <h2>Courses</h2>
            <table>
                <thead>
                    <tr>
                        <th>Code</th>
                        <th>Title</th>
                        <th>Credit Hours</th>
                        <th>Department</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((c) => (
                        <tr key={c.courseId}>
                            <td>{c.code}</td>
                            <td>{c.title}</td>
                            <td>{c.creditHours}</td>
                            <td>{c.department}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}