import "./Login.css";
import { useState } from "react";
import { useNavigate } from "react-router-dom";

import AuthLayout from "../../components/layout/AuthLayout";
import Input from "../../components/common/Input/Input";
import Button from "../../components/ui/Button/Button";
import { login } from "../../services/authService";

function Login() {

    const navigate = useNavigate();

    const [formData, setFormData] = useState({
        email: "",
        password: ""
    });

    const handleChange = (e) => {

        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });

    };

    const handleLogin = async () => {

        try {

            const response = await login(formData);

            const data = response.data;

            localStorage.setItem(
                "token",
                data.token
            );

            localStorage.setItem(
                "role",
                data.role
            );

            alert(data.message);

            if (data.role === "User") {

                navigate("/user");

            }
            else if (data.role === "Officer") {

                navigate("/officer");

            }
            else {

                navigate("/stationhead");

            }

        }
        catch (error) {

            alert(
                error.response?.data?.message ||
                "Login failed"
            );

        }

    };

    return (

        <AuthLayout>

            <div className="login-form">

                <h2>Welcome Back</h2>

                <p className="subtitle">
                    Sign in to continue
                </p>

                <Input
                    label="Email"
                    type="email"
                    name="email"
                    placeholder="Enter your email"
                    value={formData.email}
                    onChange={handleChange}
                />

                <Input
                    label="Password"
                    type="password"
                    name="password"
                    placeholder="Enter your password"
                    value={formData.password}
                    onChange={handleChange}
                />

                <Button
                    text="Login"
                    onClick={handleLogin}
                />

                <p className="register-text">

                    Don't have an account?

                    <span
                        onClick={() => navigate("/register")}
                    >
                        Create Account
                    </span>

                </p>

            </div>

        </AuthLayout>

    );

}

export default Login;