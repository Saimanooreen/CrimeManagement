import "./Sidebar.css";
import { useNavigate } from "react-router-dom";

function Sidebar({ title, menu }) {

    const navigate = useNavigate();

    return (

        <div className="sidebar">

            <h2>{title}</h2>

            <ul>

                {
                    menu.map((item, index) => (

                        <li
                            key={index}
                            onClick={() => {
                                if (item.path) {
                                    navigate(item.path);
                                }
                            }}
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