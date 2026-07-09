import { BrowserRouter, Routes, Route } from "react-router-dom";
import ManageOfficers from "../pages/ManageOfficers/ManageOfficers";
import Login from "../pages/Login/Login";
import Register from "../pages/Register/Register";
import CreateOfficer from "../pages/CreateOfficer/CreateOfficer";
import User from "../pages/User/User";
import Officer from "../pages/Officer/Officer";
import StationHead from "../pages/StationHead/StationHead";

import RegisterIncident from "../pages/Incident/RegisterIncident";
import MyIncidents from "../pages/MyIncidents/MyIncidents";
import AssignedCases from "../pages/AssignedCases/AssignedCases";
import UpdateStatus from "../pages/UpdateStatus/UpdateStatus";
import NotFound from "../pages/NotFound/NotFound";
import ProtectedRoute from "./ProtectedRoute";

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

                <Route
                    path="/officer"
                    element={
                        <ProtectedRoute>
                            <Officer />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/assigned-cases"
                    element={
                        <ProtectedRoute>
                            <AssignedCases />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/update-status/:id"
                    element={
                        <ProtectedRoute>
                            <UpdateStatus />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/stationhead"
                    element={
                        <ProtectedRoute>
                            <StationHead />
                        </ProtectedRoute>
                    }
                />
                <Route
    path="/manage-officers"
    element={
        <ProtectedRoute>
            <ManageOfficers />
        </ProtectedRoute>
    }
/>
<Route
    path="/create-officer"
    element={
        <ProtectedRoute>
            <CreateOfficer />
        </ProtectedRoute>
    }
/>
<Route
    path="*"
    element={<NotFound />}
/>
            </Routes>

        </BrowserRouter>

    );

}

export default AppRoutes;