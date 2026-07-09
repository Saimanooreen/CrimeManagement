import "./Register.css";

import { useState } from "react";
import { useNavigate } from "react-router-dom";

import AuthLayout from "../../components/layout/AuthLayout";
import Input from "../../components/common/Input/Input";
import Button from "../../components/ui/Button/Button";

import { register } from "../../services/authService";

function Register() {

    const navigate = useNavigate();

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

            const response =
                await register(formData);

            alert(response.data.message);

            navigate("/");

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Registration failed."
            );

        }

    };

    return (

        <AuthLayout>

            <div className="register-form">

                <h2>Create Account</h2>

                <p className="subtitle">
                    Register to report incidents
                </p>

                <Input
                    label="Full Name"
                    name="name"
                    value={formData.name}
                    onChange={handleChange}
                />

                <Input
                    label="Email"
                    type="email"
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
                    text="Create Account"
                    onClick={handleSubmit}
                />

                <p className="login-text">

                    Already have an account?

                    <span
                        onClick={() => navigate("/")}
                    >
                        {" "}Login
                    </span>

                </p>

            </div>

        </AuthLayout>

    );

}

export default Register;