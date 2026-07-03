import axios from "axios";

const api = axios.create({

    baseURL: "https://localhost:7235/api"

});

export default api;