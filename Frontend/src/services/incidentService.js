import api from "./api";

export const getMyIncidents = () => {

    return api.get(
        "/Incident",
        {
            headers: {
                Authorization:
                    `Bearer ${localStorage.getItem("token")}`
            }
        }
    );

};
export const registerIncident = (data) => {

    return api.post(

        "/Incident",

        data,

        {
            headers: {

                Authorization:
                    `Bearer ${localStorage.getItem("token")}`

            }

        }

    );

};