import DashboardLayout from "../../components/layout/DashboardLayout";
import {
    FaHome,
    FaClipboardList,
    FaSignOutAlt
} from "react-icons/fa";

function Officer() {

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

    return (

        <DashboardLayout
            title="Officer Dashboard"
            menu={officerMenu}
        >

            <h2>Welcome Officer 👮</h2>

            <p>
                Manage your assigned incidents here.
            </p>

        </DashboardLayout>

    );

}

export default Officer;