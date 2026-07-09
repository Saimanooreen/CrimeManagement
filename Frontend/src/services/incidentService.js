import api from "./api";

const authHeader = () => ({
    headers: {
        Authorization: `Bearer ${localStorage.getItem("token")}`
    }
});

export const getMyIncidents = () => {
    return api.get("/Incident", authHeader());
};

export const registerIncident = (data) => {
    return api.post("/Incident", data, authHeader());
};

export const updateIncidentStatus = (data) => {
    return api.put("/Incident/status", data, authHeader());
};

export const verifyIncident = (incidentId) => {
    return api.put(
        "/Incident/verify",
        {
            incidentId: incidentId
        },
        authHeader()
    );
};

export const downloadReport = async (incidentId) => {

    const response = await api.get(
        `/Incident/report/${incidentId}`,
        {
            ...authHeader(),
            responseType: "blob"
        }
    );

    const url = window.URL.createObjectURL(
        new Blob([response.data])
    );

    const link = document.createElement("a");

    link.href = url;
    link.setAttribute(
        "download",
        `IncidentReport_${incidentId}.pdf`
    );

    document.body.appendChild(link);
    link.click();
    link.remove();
};


export const autoAssignOfficer = (incidentId) => {
    return api.post(
        "/Officer/auto-assign",
        {
            incidentId: incidentId
        },
        authHeader()
    );
};