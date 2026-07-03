import "./DashboardCard.css";

function DashboardCard({

    title,

    value,

    icon

}) {

    return (

        <div className="dashboard-card">

            <div className="card-icon">

                {icon}

            </div>

            <div>

                <h3>{value}</h3>

                <p>{title}</p>

            </div>

        </div>

    );

}

export default DashboardCard;