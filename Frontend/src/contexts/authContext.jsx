import { createContext } from "react";
import { useNavigate } from "react-router-dom";
import * as authService from "../services/authService";
import usePersistedState from "../hooks/usePersistedState";
import Path from "../paths";
import Swal from "sweetalert2";

const AuthContext = createContext();

export function AuthProvider({ children }) {
    const navigate = useNavigate();
    const [auth, setAuth] = usePersistedState("auth", {});

    const loginSubmitHandler = async (values) => {
        try {
            const result = await authService.login(
                values.email,
                values.password
            );

            setAuth({
                ...result,
                accessToken: result.token,
            });

            localStorage.setItem("accessToken", result.token);
            localStorage.setItem(
                "username",
                `${result.firstName || ""} ${result.lastName || ""}`.trim()
            );
            localStorage.setItem("user_type", result.roles?.[0] || "User");
            localStorage.setItem("user_email", result.email);

            navigate(Path.Home);
        } catch (error) {
            console.error("LOGIN ERROR:", error);

            Swal.fire({
                icon: "error",
                title: "Грешка при вход",
                text: "Невалиден имейл или парола.",
                confirmButtonText: "Добре"
            });
        }
    };

    const registerSubmitHandler = async (values) => {
        const result = await authService.register(
            values.email,
            values.password
        );

        setAuth({
            ...result,
            accessToken: result.token,
        });

        localStorage.setItem("accessToken", result.token);
        localStorage.setItem("username", result.username);
        localStorage.setItem("user_img", result.img);
        localStorage.setItem("user_type", result.type);
        localStorage.setItem("user_id", result._id);

        navigate(Path.Home);
    };

    const logoutHandler = () => {
        setAuth({});

        localStorage.removeItem("accessToken");
        localStorage.removeItem("username");
        localStorage.removeItem("user_img");
        localStorage.removeItem("user_type");
        localStorage.removeItem("user_id");
        localStorage.removeItem("user_email");
    };

    const role = auth.roles?.[0] || localStorage.getItem("user_type");

    const values = {
        loginSubmitHandler,
        registerSubmitHandler,
        logoutHandler,
        username:
            auth.username ||
            `${auth.firstName || ""} ${auth.lastName || ""}`.trim() ||
            auth.email,
        userId: auth.userId,
        email: auth.email,
        role,
        isAdmin: role === "Administrator",
        isAuthenticated: !!auth.accessToken,
    };

    return (
        <AuthContext.Provider value={values}>
            {children}
        </AuthContext.Provider>
    );
}

AuthContext.displayName = "AuthContext";

export default AuthContext;
