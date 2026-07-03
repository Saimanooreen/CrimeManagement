import "./AuthLayout.css";

function AuthLayout({ children }) {

    return (

        <div className="auth-container">

            <div className="auth-left">

                <div className="logo">

                    CMS

                </div>

                <h1>

                    Crime Management
                    <br />
                    Portal

                </h1>

                <p>

                    Secure Crime Reporting &
                    Investigation Platform

                </p>

            </div>

            <div className="auth-right">

                {children}

            </div>

        </div>

    );
}

export default AuthLayout;