import { useState } from "react";
import { getProgramsLookup, registerStudent } from "./api";
import { useApi } from "./useApi";

const empty = {
    firstName: "",
    lastName: "",
    cnic: "",
    dob: "",
    gender: "M",
    email: "",
    phone: "",
    programId: "",
};

export default function RegisterStudentPage() {
    const { data: programs, loading, error } = useApi(getProgramsLookup);
    const [form, setForm] = useState(empty);
    const [message, setMessage] = useState(null);
    const [saving, setSaving] = useState(false);

    const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });

    const submit = async (e) => {
        e.preventDefault();
        setMessage(null);

        if (!/^\d{13}$/.test(form.cnic)) {
            setMessage({ type: "error", text: "CNIC must be exactly 13 digits (no dashes)." });
            return;
        }

        setSaving(true);
        try {
            const res = await registerStudent({ ...form, programId: Number(form.programId) });
            setMessage({
                type: "success",
                text: `${res.message} Roll number: ${res.result?.rollNumber}`,
            });
            setForm(empty);
        } catch (err) {
            setMessage({ type: "error", text: err.message });
        } finally {
            setSaving(false);
        }
    };

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="error">Error: {error}</p>;

    return (
        <div>
            <h2>Register Student</h2>
            {message && <div className={`msg ${message.type}`}>{message.text}</div>}

            <form className="form" onSubmit={submit}>
                <label>
                    First name
                    <input name="firstName" value={form.firstName} onChange={change} required />
                </label>
                <label>
                    Last name
                    <input name="lastName" value={form.lastName} onChange={change} />
                </label>
                <label>
                    CNIC (13 digits)
                    <input name="cnic" value={form.cnic} onChange={change} maxLength={13} required />
                </label>
                <label>
                    Date of birth
                    <input type="date" name="dob" value={form.dob} onChange={change} required />
                </label>
                <label>
                    Gender
                    <select name="gender" value={form.gender} onChange={change}>
                        <option value="M">Male</option>
                        <option value="F">Female</option>
                        <option value="O">Other</option>
                    </select>
                </label>
                <label>
                    Email
                    <input type="email" name="email" value={form.email} onChange={change} required />
                </label>
                <label>
                    Phone
                    <input name="phone" value={form.phone} onChange={change} />
                </label>
                <label>
                    Program
                    <select name="programId" value={form.programId} onChange={change} required>
                        <option value="">-- select --</option>
                        {programs.map((p) => (
                            <option key={p.id} value={p.id}>{p.label}</option>
                        ))}
                    </select>
                </label>
                <button type="submit" disabled={saving}>
                    {saving ? "Saving..." : "Register"}
                </button>
            </form>
        </div>
    );
}