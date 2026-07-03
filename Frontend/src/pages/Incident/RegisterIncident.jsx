import "./RegisterIncident.css";

import { useState } from "react";
import { useNavigate } from "react-router-dom";

import DashboardLayout from "../../components/layout/DashboardLayout";
import Input from "../../components/common/Input/Input";
import Button from "../../components/ui/Button/Button";

import { registerIncident } from "../../services/incidentService";

function RegisterIncident() {

    const navigate = useNavigate();

    const menu = [
        {
            icon: "🏠",
            label: "Dashboard"
        },
        {
            icon: "📝",
            label: "Register Incident"
        },
        {
            icon: "📋",
            label: "My Incidents"
        },
        {
            icon: "👤",
            label: "Profile"
        },
        {
            icon: "🚪",
            label: "Logout"
        }
    ];

    const [formData, setFormData] = useState({
        incidentTypeId: "",
        title: "",
        description: "",
        incidentDate: ""
    });

    const handleChange = (e) => {

        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });

    };

    const handleSubmit = async () => {

        try {

            await registerIncident(formData);

            alert("Incident registered successfully.");

            navigate("/user");

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Failed to register incident."
            );

        }

    };

    return (

        <DashboardLayout
            title="Crime Management System"
            menu={menu}
        >

            <div className="incident-form">

                <h2>Register New Incident</h2>

                <div style={{ marginBottom: "20px" }}>

                    <label>Incident Type</label>

                    <select
                        name="incidentTypeId"
                        value={formData.incidentTypeId}
                        onChange={handleChange}
                        style={{
                            width: "100%",
                            padding: "12px",
                            marginTop: "8px",
                            borderRadius: "8px"
                        }}
                    >

                        <option value="">
                            Select Incident Type
                        </option>

                        <option value="1">
                            Theft
                        </option>

                        <option value="2">
                            Burglary
                        </option>

                        <option value="3">
                            Cyber Crime
                        </option>

                        <option value="4">
                            Missing Person
                        </option>

                    </select>

                </div>

                <Input
                    label="Title"
                    name="title"
                    value={formData.title}
                    onChange={handleChange}
                    placeholder="Enter title"
                />

                <Input
                    label="Description"
                    name="description"
                    value={formData.description}
                    onChange={handleChange}
                    placeholder="Describe the incident"
                />

                <Input
                    label="Incident Date"
                    type="date"
                    name="incidentDate"
                    value={formData.incidentDate}
                    onChange={handleChange}
                />

                <Button
                    text="Submit Incident"
                    onClick={handleSubmit}
                />

            </div>

        </DashboardLayout>

    );

}

export default RegisterIncident;