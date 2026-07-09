import { useEffect, useState } from "react";

import DashboardLayout from "../../components/layout/DashboardLayout";
import IncidentTable from "../../components/common/IncidentTable/IncidentTable";

import {
    getAllOfficers,
    deleteOfficer
} from "../../services/officerService";

import {
    FaHome,
    FaUsers,
    FaSignOutAlt,
    FaPlus
} from "react-icons/fa";

import { useNavigate } from "react-router-dom";

function ManageOfficers() {

    const navigate = useNavigate();

    const [officers, setOfficers] = useState([]);

    const menu = [

        {
            icon: <FaHome />,
            label: "Dashboard",
            path: "/stationhead"
        },

        {
            icon: <FaUsers />,
            label: "Manage Officers",
            path: "/manage-officers"
        },

        {
            icon: <FaSignOutAlt />,
            label: "Logout",
            path: "/",
            action: "logout"
        }

    ];

    useEffect(() => {

        loadOfficers();

    }, []);

    const loadOfficers = async () => {

        try {

            const response =
                await getAllOfficers();

            setOfficers(response.data);

        }
        catch (error) {

            console.log(error);

        }

    };

    const handleDelete = async (id) => {

        if (!window.confirm("Deactivate this officer?")) {

            return;

        }

        try {

            await deleteOfficer(id);

            alert("Officer deactivated successfully.");

            loadOfficers();

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Failed."
            );

        }

    };

    return (

        <DashboardLayout
            title="Station Head Dashboard"
            menu={menu}
        >

            <div
                style={{
                    display: "flex",
                    justifyContent: "space-between",
                    alignItems: "center"
                }}
            >

                <h2>Manage Officers</h2>

                <button
                    onClick={() =>
                        navigate("/create-officer")
                    }
                >
                    <FaPlus /> Add Officer
                </button>

            </div>

            <br />

            <table className="incident-table">

                <thead>

                    <tr>

                        <th>Name</th>
                        <th>Email</th>
                        <th>Active Cases</th>
                        <th>Action</th>

                    </tr>

                </thead>

                <tbody>

                    {

                        officers.map((officer) => (

                            <tr key={officer.officerId}>

                                <td>{officer.name}</td>

                                <td>{officer.email}</td>

                               <td>{officer.activeCases}</td>

                                <td>

                                    <button
                                        onClick={() =>
                                            handleDelete(officer.officerId)
                                        }
                                    >
                                        Deactivate
                                    </button>

                                </td>

                            </tr>

                        ))

                    }

                </tbody>

            </table>

        </DashboardLayout>

    );

}

export default ManageOfficers;