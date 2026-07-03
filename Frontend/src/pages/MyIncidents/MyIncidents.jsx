import { useEffect, useState } from "react";

import DashboardLayout from "../../components/layout/DashboardLayout";
import IncidentTable from "../../components/common/IncidentTable/IncidentTable";

import { getMyIncidents } from "../../services/incidentService";

function MyIncidents() {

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
            title="Crime Management System"
            menu={menu}
        >

            <h2>
                My Incidents
            </h2>

            <p>
                View all the incidents you have registered.
            </p>

            <IncidentTable
                incidents={incidents}
            />

        </DashboardLayout>

    );

}

export default MyIncidents;