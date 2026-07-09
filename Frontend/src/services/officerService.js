import api from "./api";

const authHeader = () => ({
    headers: {
        Authorization: `Bearer ${localStorage.getItem("token")}`
    }
});

export const getAllOfficers = () => {
    return api.get(
        "/Officer",
        authHeader()
    );
};

export const createOfficer = (data) => {
    return api.post(
        "/Officer",
        data,
        authHeader()
    );
};

export const deleteOfficer = (id) => {
    return api.delete(
        `/Officer/${id}`,
        authHeader()
    );
};