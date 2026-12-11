import { useState } from "react";
import { getOpenInvoices, recordPayment } from "./api";
import { useApi } from "./useApi";

export default function PaymentPage() {
    const { data: invoices, loading, error, reload } = useApi(getOpenInvoices);
    const [invoiceId, setInvoiceId] = useState("");
    const [amount, setAmount] = useState("");
    const [method, setMethod] = useState("Cash");
    const [message, setMessage] = useState(null);
    const [saving, setSaving] = useState(false);

    const submit = async (e) => {
        e.preventDefault();
        setMessage(null);
        setSaving(true);
        try {
            const res = await recordPayment({
                invoiceId: Number(invoiceId),
                amount: Number(amount),
                method,
            });
            setMessage({
                type: "success",
                text: `${res.message} Invoice status: ${res.result?.status}`,
            });
            setInvoiceId("");
            setAmount("");
            reload();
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
            <h2>Record Payment</h2>
            {message && <div className={`msg ${message.type}`}>{message.text}</div>}

            {invoices.length === 0 ? (
                <p>No pending invoices.</p>
            ) : (
                <form className="form" onSubmit={submit}>
                    <label>
                        Invoice
                        <select value={invoiceId} onChange={(e) => setInvoiceId(e.target.value)} required>
                            <option value="">-- select --</option>
                            {invoices.map((i) => (
                                <option key={i.id} value={i.id}>{i.label}</option>
                            ))}
                        </select>
                    </label>
                    <label>
                        Amount
                        <input
                            type="number"
                            min="1"
                            step="0.01"
                            value={amount}
                            onChange={(e) => setAmount(e.target.value)}
                            required
                        />
                    </label>
                    <label>
                        Method
                        <select value={method} onChange={(e) => setMethod(e.target.value)}>
                            <option>Cash</option>
                            <option>Bank</option>
                            <option>Online</option>
                        </select>
                    </label>
                    <button type="submit" disabled={saving}>
                        {saving ? "Saving..." : "Record payment"}
                    </button>
                </form>
            )}
        </div>
    );
}