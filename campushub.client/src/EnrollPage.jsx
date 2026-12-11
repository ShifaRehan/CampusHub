import { useState } from "react";
import { enroll, getOfferingsLookup, getStudentsLookup } from "./api";
import { useApi } from "./useApi";

export default function EnrollPage() {
    const students = useApi(getStudentsLookup);
    const offerings = useApi(getOfferingsLookup);
    const [studentId, setStudentId] = useState("");
    const [offeringId, setOfferingId] = useState("");
    const [message, setMessage] = useState(null);
    const [saving, setSaving] = useState(false);

    const submit = async (e) => {
        e.preventDefault();
        setMessage(null);
        setSaving(true);
        try {
            const res = await enroll({
                studentId: Number(studentId),
                offeringId: Number(offeringId),
            });
            setMessage({ type: "success", text: res.message });
        } catch (err) {
            setMessage({ type: "error", text: err.message });
        } finally {
            setSaving(false);
        }
    };

    if (students.loading || offerings.loading) return <p>Loading...</p>;
    const loadError = students.error || offerings.error;
    if (loadError) return <p className="error">Error: {loadError}</p>;

    return (
        <div>
            <h2>Enroll in Course</h2>
            {message && <div className={`msg ${message.type}`}>{message.text}</div>}

            <form className="form" onSubmit={submit}>
                <label>
                    Student
                    <select value={studentId} onChange={(e) => setStudentId(e.target.value)} required>
                        <option value="">-- select --</option>
                        {students.data.map((s) => (
                            <option key={s.id} value={s.id}>{s.label}</option>
                        ))}
                    </select>
                </label>
                <label>
                    Course (active semester)
                    <select value={offeringId} onChange={(e) => setOfferingId(e.target.value)} required>
                        <option value="">-- select --</option>
                        {offerings.data.map((o) => (
                            <option key={o.id} value={o.id}>{o.label}</option>
                        ))}
                    </select>
                </label>
                <button type="submit" disabled={saving}>
                    {saving ? "Enrolling..." : "Enroll"}
                </button>
            </form>
        </div>
    );
}