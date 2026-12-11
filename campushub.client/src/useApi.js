import { useEffect, useState } from "react";

export function useApi(fetcher) {
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [version, setVersion] = useState(0);

    useEffect(() => {
        fetcher()
            .then((d) => {
                setData(d);
                setError(null);
            })
            .catch((err) => setError(err.message))
            .finally(() => setLoading(false));
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [version]);

    return { data, loading, error, reload: () => setVersion((v) => v + 1) };
}