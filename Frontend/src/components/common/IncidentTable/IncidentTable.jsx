import "./IncidentTable.css";

function IncidentTable({ incidents }) {

    if (incidents.length === 0) {

        return (

            <p
                style={{
                    marginTop: "20px",
                    textAlign: "center"
                }}
            >
                No incidents found.
            </p>

        );

    }

    return (

        <table className="incident-table">

            <thead>

                <tr>

                    <th>Incident No</th>
                    <th>Title</th>
                    <th>Status</th>
                    <th>Date</th>

                </tr>

            </thead>

            <tbody>

                {
                    incidents.map((incident) => (

                        <tr
                            key={incident.incidentId}
                        >

                            <td>{incident.incidentNumber}</td>

                            <td>{incident.title}</td>

                            <td>{incident.status}</td>

                            <td>
                                {
                                    new Date(
                                        incident.createdAt
                                    ).toLocaleDateString()
                                }
                            </td>

                        </tr>

                    ))
                }

            </tbody>

        </table>

    );

}

export default IncidentTable;