import { useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

import DashboardLayout from "../../components/layout/DashboardLayout";
import Button from "../../components/ui/Button/Button";

import { updateIncidentStatus } from "../../services/incidentService";

import {
    FaHome,
    FaClipboardList,
    FaSignOutAlt
} from "react-icons/fa";

function UpdateStatus() {

    const navigate = useNavigate();
    const { id } = useParams();

    const [status, setStatus] = useState("Active");

    const officerMenu = [

        {
            icon: <FaHome />,
            label: "Dashboard",
            path: "/officer"
        },

        {
            icon: <FaClipboardList />,
            label: "Assigned Cases",
            path: "/assigned-cases"
        },

        {
            icon: <FaSignOutAlt />,
            label: "Logout",
            path: "/",
            action: "logout"
        }

    ];

    const handleSubmit = async () => {

        try {

            await updateIncidentStatus({

                incidentId: Number(id),

                status: status

            });

            alert("Status updated successfully.");

            navigate("/assigned-cases");

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Failed to update status."
            );

        }

    };

    return (

        <DashboardLayout
            title="Officer Dashboard"
            menu={officerMenu}
        >

            <h2>Update Incident Status</h2>

            <br />

            <label>Status</label>

            <br />
            <br />

            <select
                value={status}
                onChange={(e) => setStatus(e.target.value)}
                style={{
                    width: "300px",
                    padding: "12px",
                    borderRadius: "8px",
                    marginBottom: "20px"
                }}
            >

                <option value="Active">Active</option>
                <option value="Closed">Closed</option>

            </select>

            <br />

            <Button
                text="Update Status"
                onClick={handleSubmit}
            />

        </DashboardLayout>

    );

}

export default UpdateStatus;