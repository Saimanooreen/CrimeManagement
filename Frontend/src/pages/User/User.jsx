import { useEffect, useState } from "react";

import DashboardLayout from "../../components/layout/DashboardLayout";
import DashboardCard from "../../components/ui/DashboardCard/DashboardCard";
import IncidentTable from "../../components/common/IncidentTable/IncidentTable";

import { getMyIncidents } from "../../services/incidentService";

function User() {

    const [incidents, setIncidents] = useState([]);

    const menu = [

        {
            icon: "🏠",
            label: "Dashboard",
            path: "/user"
        },

        {
            icon: "📝",
            label: "Register Incident",
            path: "/register-incident"
        },

        {
            icon: "📋",
            label: "My Incidents",
            path: "/my-incidents"
        },

        {
            icon: "👤",
            label: "Profile",
            path: "/profile"
        },

        {
            icon: "🚪",
            label: "Logout",
            path: "/"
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
            title="Crime Management System"
            menu={menu}
        >

            <h2>
                Welcome User 👋
            </h2>

            <p>
                Manage your incidents from one place.
            </p>

            <br />

            <div
                style={{
                    display: "grid",
                    gridTemplateColumns: "repeat(4, 1fr)",
                    gap: "20px"
                }}
            >

                <DashboardCard
                    title="My Incidents"
                    value={incidents.length}
                    icon="📋"
                />

                <DashboardCard
                    title="Pending"
                    value={
                        incidents.filter(
                            incident =>
                                incident.status === "Initiated"
                        ).length
                    }
                    icon="⏳"
                />

                <DashboardCard
                    title="Verified"
                    value={
                        incidents.filter(
                            incident =>
                                incident.status === "Verified"
                        ).length
                    }
                    icon="✅"
                />

                <DashboardCard
                    title="Profile"
                    value="1"
                    icon="👤"
                />

            </div>

            <h2
                style={{
                    marginTop: "40px"
                }}
            >
                My Recent Incidents
            </h2>

            <IncidentTable
                incidents={incidents}
            />

        </DashboardLayout>

    );

}

export default User;