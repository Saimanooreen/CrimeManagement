import { useState } from "react";
import { useNavigate } from "react-router-dom";

import DashboardLayout from "../../components/layout/DashboardLayout";
import Input from "../../components/common/Input/Input";
import Button from "../../components/ui/Button/Button";

import { createOfficer } from "../../services/officerService";

import {
    FaHome,
    FaUsers,
    FaSignOutAlt
} from "react-icons/fa";

function CreateOfficer() {

    const navigate = useNavigate();

    const menu = [

        {
            icon: <FaHome />,
            label: "Dashboard",
            path: "/stationhead"
        },

        {
            icon: <FaUsers />,
            label: "Manage Officers",
            path: "/manage-officers"
        },

        {
            icon: <FaSignOutAlt />,
            label: "Logout",
            path: "/",
            action: "logout"
        }

    ];

    const [formData, setFormData] = useState({

        name: "",

        email: "",

        password: "",

        phoneNumber: "",

        address: "",

        dateOfBirth: "",

        aadhaarNumber: "",

        panNumber: ""

    });

    const handleChange = (e) => {

        setFormData({

            ...formData,

            [e.target.name]: e.target.value

        });

    };

    const handleSubmit = async () => {

        try {

            await createOfficer(formData);

            alert("Officer created successfully.");

            navigate("/manage-officers");

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Unable to create officer."
            );

        }

    };

    return (

        <DashboardLayout
            title="Station Head Dashboard"
            menu={menu}
        >

            <div className="incident-form">

                <h2>Create Officer</h2>

                <Input
                    label="Name"
                    name="name"
                    value={formData.name}
                    onChange={handleChange}
                />

                <Input
                    label="Email"
                    name="email"
                    value={formData.email}
                    onChange={handleChange}
                />

                <Input
                    label="Password"
                    type="password"
                    name="password"
                    value={formData.password}
                    onChange={handleChange}
                />

                <Input
                    label="Phone Number"
                    name="phoneNumber"
                    value={formData.phoneNumber}
                    onChange={handleChange}
                />

                <Input
                    label="Address"
                    name="address"
                    value={formData.address}
                    onChange={handleChange}
                />

                <Input
                    label="Date Of Birth"
                    type="date"
                    name="dateOfBirth"
                    value={formData.dateOfBirth}
                    onChange={handleChange}
                />

                <Input
                    label="Aadhaar Number"
                    name="aadhaarNumber"
                    value={formData.aadhaarNumber}
                    onChange={handleChange}
                />

                <Input
                    label="PAN Number"
                    name="panNumber"
                    value={formData.panNumber}
                    onChange={handleChange}
                />

                <Button
                    text="Create Officer"
                    onClick={handleSubmit}
                />

            </div>

        </DashboardLayout>

    );

}

export default CreateOfficer;