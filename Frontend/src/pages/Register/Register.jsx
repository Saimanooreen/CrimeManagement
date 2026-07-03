import "./Register.css";

import AuthLayout from "../../components/layout/AuthLayout";
import Input from "../../components/common/Input/Input";
import Button from "../../components/ui/Button/Button";

function Register() {
    return (
        <AuthLayout>

            <div className="register-form">

                <h2>Create Account</h2>

                <p className="subtitle">
                    Register to report incidents
                </p>

                <Input
                    label="Full Name"
                    type="text"
                    placeholder="Enter your full name"
                />

                <Input
                    label="Email"
                    type="email"
                    placeholder="Enter your email"
                />

                <Input
                    label="Password"
                    type="password"
                    placeholder="Create a password"
                />

                <Button text="Create Account" />

                <p className="login-text">
                    Already have an account?
                    <span> Login</span>
                </p>

            </div>

        </AuthLayout>
    );
}

export default Register;