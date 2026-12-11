import { getDefaulters } from "./api";
import { useApi } from "./useApi";

const money = (n) => Number(n).toLocaleString();

export default function DefaultersPage() {
    const { data, loading, error } = useApi(getDefaulters);

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="error">Error: {error}</p>;

    return (
        <div>
            <h2>Fee Defaulters</h2>
            {data.length === 0 ? (
                <p>No defaulters. All fees are cleared.</p>
            ) : (
                <table>
                    <thead>
                        <tr>
                            <th>Roll Number</th>
                            <th>Name</th>
                            <th>Amount</th>
                            <th>Paid</th>
                            <th>Balance</th>
                            <th>Due Date</th>
                            <th>Status</th>
                        </tr>
                    </thead>
                    <tbody>
                        {data.map((d) => (
                            <tr key={d.invoiceId}>
                                <td>{d.rollNumber}</td>
                                <td>{d.studentName}</td>
                                <td>{money(d.amount)}</td>
                                <td>{money(d.paid)}</td>
                                <td><strong>{money(d.balance)}</strong></td>
                                <td>{d.dueDate}</td>
                                <td>{d.status}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </div>
    );
}