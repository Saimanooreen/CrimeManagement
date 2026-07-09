import { useEffect, useState } from "react";
import { FaUsers } from "react-icons/fa";
import DashboardLayout from "../../components/layout/DashboardLayout";
import DashboardCard from "../../components/ui/DashboardCard/DashboardCard";
import IncidentTable from "../../components/common/IncidentTable/IncidentTable";

import { getMyIncidents } from "../../services/incidentService";

import {
    FaHome,
    FaClipboardList,
    FaCheckCircle,
    FaFilePdf,
    FaSignOutAlt
} from "react-icons/fa";

function StationHead() {

    const [incidents, setIncidents] = useState([]);

    const menu = [

        {
            icon: <FaHome />,
            label: "Dashboard",
            path: "/stationhead"
        },

        {
            icon: <FaClipboardList />,
            label: "All Incidents",
            path: "/stationhead"
        },

        {
            icon: <FaCheckCircle />,
            label: "Verify Incidents",
            path: "/stationhead"
        },

        {
            icon: <FaFilePdf />,
            label: "Reports",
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

        loadIncidents();

    }, []);

    const loadIncidents = async () => {

        try {

            const response = await getMyIncidents();

            setIncidents(response.data);

        }
        catch (error) {

            console.log(error);

        }

    };

    return (

        <DashboardLayout
            title="Station Head Dashboard"
            menu={menu}
        >

            <h2>Welcome Station Head 👮</h2>

            <p>Manage all incidents in the system.</p>

            <br />

            <div
                style={{
                    display: "grid",
                    gridTemplateColumns: "repeat(4,1fr)",
                    gap: "20px"
                }}
            >

                <DashboardCard
                    title="Total"
                    value={incidents.length}
                    icon="📋"
                />

                <DashboardCard
                    title="Initiated"
                    value={
                        incidents.filter(
                            i => i.status === "Initiated"
                        ).length
                    }
                    icon="🟡"
                />

                <DashboardCard
                    title="Verified"
                    value={
                        incidents.filter(
                            i => i.status === "Verified"
                        ).length
                    }
                    icon="✅"
                />

                <DashboardCard
                    title="Closed"
                    value={
                        incidents.filter(
                            i => i.status === "Closed"
                        ).length
                    }
                    icon="🔒"
                />

            </div>

            <br />
            <IncidentTable
    incidents={incidents}
    showVerify={true}
    showReport={true}
    onRefresh={loadIncidents}
/>

  

        </DashboardLayout>

    );

}

export default StationHead;