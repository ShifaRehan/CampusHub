// 401 par session khatam, 403 par ijazat nahi
async function handle(response) {
    if (response.status === 401) {
        window.dispatchEvent(new Event("auth-expired"));
        throw new Error("Your session has expired. Please sign in again.");
    }
    if (response.status === 403) {
        throw new Error("You do not have permission to do this.");
    }
    const data = await response.json().catch(() => ({}));
    if (!response.ok) {
        throw new Error(data.message || data.title || `Server error: ${response.status}`);
    }
    return data;
}

async function getJson(url) {
    return handle(await fetch(url));
}

async function postJson(url, body) {
    return handle(
        await fetch(url, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(body),
        })
    );
}

// ---- Auth ----
export async function getMe() {
    const response = await fetch("/api/auth/me");
    if (response.status === 401) return null;
    if (!response.ok) throw new Error(`Server error: ${response.status}`);
    return response.json();
}

export async function login(body) {
    const response = await fetch("/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body),
    });
    const data = await response.json().catch(() => ({}));
    if (!response.ok) throw new Error(data.message || "Login failed.");
    return data;
}

export async function logout() {
    await fetch("/api/auth/logout", { method: "POST" });
}

// ---- Data ----
export const getStudents = () => getJson("/api/students");
export const getCourses = () => getJson("/api/courses");
export const getTimetable = () => getJson("/api/timetable");
export const getDefaulters = () => getJson("/api/fees/defaulters");
export const getSummary = () => getJson("/api/dashboard");

export const getProgramsLookup = () => getJson("/api/lookups/programs");
export const getStudentsLookup = () => getJson("/api/lookups/students");
export const getOfferingsLookup = () => getJson("/api/lookups/offerings");
export const getOpenInvoices = () => getJson("/api/lookups/open-invoices");

export const registerStudent = (body) => postJson("/api/operations/register-student", body);
export const enroll = (body) => postJson("/api/operations/enroll", body);
export const recordPayment = (body) => postJson("/api/operations/record-payment", body);