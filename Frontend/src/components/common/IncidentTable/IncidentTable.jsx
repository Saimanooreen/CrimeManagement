import "./IncidentTable.css";

import { useNavigate } from "react-router-dom";

import {
    verifyIncident,
    downloadReport,
    autoAssignOfficer
} from "../../../services/incidentService";

function IncidentTable({

    incidents,

    showUpdate = false,

    showVerify = false,

    showReport = false,

    onRefresh

}) {

    const navigate = useNavigate();

    const handleAutoAssign = async (incidentId) => {

        try {

            await autoAssignOfficer(incidentId);

            alert("Officer assigned successfully.");

            if (onRefresh) {

                onRefresh();

            }

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Unable to assign officer."
            );

        }

    };

    const handleVerify = async (incidentId) => {

        try {

            await verifyIncident(incidentId);

            alert("Incident verified successfully.");

            if (onRefresh) {

                onRefresh();

            }

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Unable to verify incident."
            );

        }

    };

    const handleDownload = async (incidentId) => {

        try {

            await downloadReport(incidentId);

        }
        catch {

            alert("Unable to download report.");

        }

    };

    return (

        <table className="incident-table">

            <thead>

                <tr>

                    <th>Incident No</th>
                    <th>Title</th>
                    <th>Status</th>
                    <th>Date</th>

                    {
                        (showUpdate ||
                            showVerify ||
                            showReport) &&

                        <th>Actions</th>
                    }

                </tr>

            </thead>

            <tbody>

                {

                    incidents.map((incident) => (

                        <tr key={incident.incidentId}>

                            <td>{incident.incidentNumber}</td>

                            <td>{incident.title}</td>

                            <td>{incident.status}</td>

                            <td>
                                {new Date(
                                    incident.createdAt
                                ).toLocaleDateString()}
                            </td>

                            {

                                (showUpdate ||
                                    showVerify ||
                                    showReport) &&

                                <td>

                                    {/* Officer */}

                                    {
                                        showUpdate &&

                                        <button
                                            onClick={() =>
                                                navigate(
                                                    `/update-status/${incident.incidentId}`
                                                )
                                            }
                                        >
                                            Update
                                        </button>
                                    }

                                    {/* Station Head */}

                                    {
                                        showVerify &&
                                        incident.status === "Initiated" &&

                                        <button
                                            style={{ marginLeft: "10px" }}
                                            onClick={() =>
                                                handleAutoAssign(
                                                    incident.incidentId
                                                )
                                            }
                                        >
                                            Auto Assign
                                        </button>
                                    }

                                    {
                                        showVerify &&
                                        incident.status === "Closed" &&

                                        <button
                                            style={{ marginLeft: "10px" }}
                                            onClick={() =>
                                                handleVerify(
                                                    incident.incidentId
                                                )
                                            }
                                        >
                                            Verify
                                        </button>
                                    }

                                    {
                                        showReport &&
                                        incident.status === "Verified" &&

                                        <button
                                            style={{ marginLeft: "10px" }}
                                            onClick={() =>
                                                handleDownload(
                                                    incident.incidentId
                                                )
                                            }
                                        >
                                            PDF
                                        </button>
                                    }

                                </td>

                            }

                        </tr>

                    ))

                }

            </tbody>

        </table>

    );

}

export default IncidentTable;