import { useEffect, useState } from "react";
import * as usersService from "../services/usersService";
import CreateUsersModal from "../components/CreateUsersModal";
import Button from "react-bootstrap/Button";
import Table from "react-bootstrap/Table";
import Spinner from "react-bootstrap/Spinner";
import Alert from "react-bootstrap/Alert";
import Swal from "sweetalert2";

const initialFormData = {
    firstName: "",
    lastName: "",
    email: "",
    password: "",
    role: "User",
    uin: "",
    codSpec: "",
    address: ""
};

export default function Users() {
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showModal, setShowModal] = useState(false);
    const [formData, setFormData] = useState(initialFormData);
    const [editId, setEditId] = useState(null);
    const [error, setError] = useState("");

    const isEdit = editId !== null;

    useEffect(() => {
        loadUsers();
    }, []);

    const loadUsers = async () => {
        try {
            setLoading(true);
            setError("");

            const result = await usersService.getAll();
            setUsers(Array.isArray(result) ? result : []);
        } catch (err) {
            console.error("Грешка при зареждане на потребителите:", err);
            setError("Възникна грешка при зареждане на потребителите.");
        } finally {
            setLoading(false);
        }
    };

    const resetForm = () => {
        setFormData({ ...initialFormData });
        setEditId(null);
    };

    const handleCloseModal = () => {
        setShowModal(false);
        resetForm();
    };

    const handleAdd = () => {
        resetForm();
        setShowModal(true);
    };

    const handleEdit = (user) => {
        setEditId(user.id);

        setFormData({
            firstName: user.firstName || "",
            lastName: user.lastName || "",
            email: user.email || "",
            password: "",
            role: user.roles?.[0] || "User",
            uin: user.uin || "",
            codSpec: user.codSpec || "",
            address: user.address || ""
        });

        setShowModal(true);
    };

    const handleSave = async () => {
        try {
            setError("");

            const payload = {
                firstName: formData.firstName.trim(),
                lastName: formData.lastName.trim(),
                email: formData.email.trim(),
                role: formData.role,
                uin: formData.role === "User"
                    ? formData.uin.trim()
                    : null,
                codSpec: formData.role === "User"
                    ? formData.codSpec.trim()
                    : null,
                address: formData.role === "User"
                    ? formData.address.trim()
                    : null,
                ...(formData.password?.trim()
                    ? { password: formData.password }
                    : {})
            };

            if (isEdit) {
                await usersService.update(editId, payload);

                await Swal.fire({
                    icon: "success",
                    title: "Успешна редакция",
                    text: "Данните на потребителя са обновени.",
                    confirmButtonText: "Добре"
                });
            } else {
                await usersService.create({
                    ...payload,
                    password: formData.password
                });

                await Swal.fire({
                    icon: "success",
                    title: "Успешно създаване",
                    text: "Потребителят е създаден.",
                    confirmButtonText: "Добре"
                });
            }

            handleCloseModal();
            await loadUsers();
        } catch (err) {
            console.error("Грешка при запис на потребител:", err);

            const message =
                err?.response?.data?.message ||
                err?.response?.data?.title ||
                err?.response?.data?.errors?.join?.("\n") ||
                "Възникна грешка при запис на потребителя.";

            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: message,
                confirmButtonText: "Затвори"
            });
        }
    };

    return (
    <main id="main" className="main">
        <div className="pagetitle">
            <h1>Потребители</h1>

            <nav>
                <ol className="breadcrumb">
                    <li className="breadcrumb-item">Начало</li>
                    <li className="breadcrumb-item active">
                        Потребители
                    </li>
                </ol>
            </nav>
        </div>

        <section className="section">
            <div className="card">
                <div className="card-body">

                    <div className="d-flex justify-content-between align-items-center mt-3 mb-3">
                        <h5 className="card-title mb-0">
                            Списък с потребители
                        </h5>

                        <Button
                            variant="primary"
                            onClick={handleAdd}
                        >
                            <i className="bi bi-plus-circle me-2"></i>
                            Нов потребител
                        </Button>
                    </div>

                    {error && (
                        <Alert
                            variant="danger"
                            dismissible
                            onClose={() => setError("")}
                        >
                            {error}
                        </Alert>
                    )}

                    {loading ? (
                        <div className="text-center p-5">
                            <Spinner animation="border" />
                            <div className="mt-2">
                                Зареждане на потребителите...
                            </div>
                        </div>
                    ) : (
                        <div className="table-responsive">
                            <table className="table table-striped table-hover w-100">
                                <thead>
                                    <tr>
                                        <th>#</th>
                                        <th>Име</th>
                                        <th>Фамилия</th>
                                        <th>Имейл</th>
                                        <th>Роля</th>
                                        <th>Действия</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {users.map((user, index) => (
                                        <tr key={user.id}>
                                            <td>{index + 1}</td>
                                            <td>{user.firstName}</td>
                                            <td>{user.lastName}</td>
                                            <td>{user.email}</td>
                                            <td>
                                                {user.roles?.includes("Administrator")
                                                    ? "Администратор"
                                                    : "Лекар"}
                                            </td>
                                            <td>
                                                <i
                                                    className="bi bi-pencil-square edit_but"
                                                    title="Редакция"
                                                    onClick={() => handleEdit(user)}
                                                    style={{ cursor: "pointer" }}
                                                />
                                            </td>
                                        </tr>
                                    ))}

                                    {users.length === 0 && (
                                        <tr>
                                            <td colSpan="6" className="text-center">
                                                Няма регистрирани потребители.
                                            </td>
                                        </tr>
                                    )}
                                </tbody>
                            </table>
                        </div>
                    )}

                </div>
            </div>
        </section>

        <CreateUsersModal
            showModal={showModal}
            showm={setShowModal}
            formData={formData}
            setFormData={setFormData}
            handleAdd={handleSave}
            isEdit={isEdit}
        />
    </main>
);
}
