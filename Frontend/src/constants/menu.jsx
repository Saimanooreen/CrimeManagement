import {
    FaHome,
    FaClipboardList,
    FaPlusCircle,
    FaSignOutAlt
} from "react-icons/fa";

export const userMenu = [

    {
        icon: <FaHome />,
        label: "Dashboard",
        path: "/user"
    },

    {
        icon: <FaPlusCircle />,
        label: "Register Incident",
        path: "/register-incident"
    },

    {
        icon: <FaClipboardList />,
        label: "My Incidents",
        path: "/my-incidents"
    },

   

    {
        icon: <FaSignOutAlt />,
        label: "Logout",
        path: "/",
        action: "logout"
    }

];