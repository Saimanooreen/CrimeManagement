import "./DashboardLayout.css";

import Sidebar from "./Sidebar";
import Header from "./Header";

function DashboardLayout({

    title,

    menu,

    children

}){

    return(

        <div className="dashboard-layout">

            <Sidebar

                title={title}

                menu={menu}

            />

            <div className="dashboard-content">

                <Header

                    title={title}

                />

                <div className="page-content">

                    {children}

                </div>

            </div>

        </div>

    );

}

export default DashboardLayout;