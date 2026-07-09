import { useEffect, useState } from "react";

import DashboardLayout from "../../components/layout/DashboardLayout";
import IncidentTable from "../../components/common/IncidentTable/IncidentTable";

import { getMyIncidents } from "../../services/incidentService";

import {
    FaHome,
    FaClipboardList,
    FaSignOutAlt
} from "react-icons/fa";

function AssignedCases() {

    const [incidents, setIncidents] = useState([]);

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

    useEffect(() => {

        loadIncidents();

    }, []);

    const loadIncidents = async () => {

        try {

            const response =
                await getMyIncidents();

            setIncidents(response.data);

        }
        catch (error) {

            console.log(error);

        }

    };

    return (

        <DashboardLayout
            title="Officer Dashboard"
            menu={officerMenu}
        >

            <h2>Assigned Cases</h2>

            <p>
                These are the incidents assigned to you.
            </p>

          <IncidentTable
    incidents={incidents}
    showUpdate={true}
/>

        </DashboardLayout>

    );

}

export default AssignedCases;