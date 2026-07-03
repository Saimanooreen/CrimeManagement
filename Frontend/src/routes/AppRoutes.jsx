import { BrowserRouter, Routes, Route } from "react-router-dom";

import Login from "../pages/Login/Login";
import Register from "../pages/Register/Register";
import User from "../pages/User/User";
import RegisterIncident from "../pages/Incident/RegisterIncident";
import MyIncidents from "../pages/MyIncidents/MyIncidents";

import ProtectedRoute from "./ProtectedRoute";

// import Officer from "../pages/Officer/Officer";
// import StationHead from "../pages/StationHead/StationHead";

function AppRoutes() {

    return (

        <BrowserRouter>

            <Routes>

                <Route
                    path="/"
                    element={<Login />}
                />

                <Route
                    path="/register"
                    element={<Register />}
                />

                <Route
                    path="/user"
                    element={
                        <ProtectedRoute>
                            <User />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/register-incident"
                    element={
                        <ProtectedRoute>
                            <RegisterIncident />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/my-incidents"
                    element={
                        <ProtectedRoute>
                            <MyIncidents />
                        </ProtectedRoute>
                    }
                />

                {/* <Route
                    path="/officer"
                    element={<Officer />}
                /> */}

                {/* <Route
                    path="/stationhead"
                    element={<StationHead />}
                /> */}

            </Routes>

        </BrowserRouter>

    );

}

export default AppRoutes;