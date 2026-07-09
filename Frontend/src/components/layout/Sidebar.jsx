import "./Sidebar.css";
import { useNavigate } from "react-router-dom";

function Sidebar({ title, menu }) {

    const navigate = useNavigate();

    const handleMenuClick = (item) => {

        if (item.label === "Logout") {

            localStorage.removeItem("token");
            localStorage.removeItem("role");
            localStorage.removeItem("email");

            navigate("/");

            return;
        }

        if (item.path) {

            navigate(item.path);

        }

    };

    return (

        <div className="sidebar">

            <h2>{title}</h2>

            <ul>

                {
                    menu.map((item, index) => (

                        <li
                            key={index}
                            onClick={() => handleMenuClick(item)}
                        >

                            {item.icon}

                            <span>{item.label}</span>

                        </li>

                    ))
                }

            </ul>

        </div>

    );

}

export default Sidebar;