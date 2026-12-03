
import { useEffect, useState } from "react";
import * as usersService from "../services/usersService";
import Swal from "sweetalert2";

export default function Users() {
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showForm, setShowForm] = useState(false);

    const [formData, setFormData] = useState({
        firstName: "",
        lastName: "",
        email: "",
        password: "",
        role: "User"
    });

    const loadUsers = async () => {
        try {
            const result = await usersService.getAll();
            setUsers(result);
        } catch (err) {
            Swal.fire("Грешка", err.message, "error");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadUsers();
    }, []);

    const handleChange = (e) => {
        const { name, value } = e.target;

        setFormData(old => ({
            ...old,
            [name]: value
        }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        try {
            await usersService.create(formData);

            Swal.fire(
                "Успех",
                "Потребителят е създаден успешно.",
                "success"
            );

            setFormData({
                firstName: "",
                lastName: "",
                email: "",
                password: "",
                role: "User"
            });

            setShowForm(false);
            await loadUsers();
        } catch (err) {
            Swal.fire(
                "Грешка",
                err.message || "Неуспешно създаване на потребител.",
                "error"
            );
        }
    };

    return (
        <div className="container-fluid">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h3>Управление на потребители</h3>

                <button
                    className="btn btn-primary"
                    onClick={() => setShowForm(!showForm)}
                >
                    {showForm ? "Отказ" : "Нов потребител"}
                </button>
            </div>

            {showForm && (
                <div className="card mb-4">
                    <div className="card-body">
                        <h5 className="card-title">Нов потребител</h5>

                        <form onSubmit={handleSubmit}>
                            <div className="row">
                                <div className="col-md-6 mb-3">
                                    <label className="form-label">Име</label>
                                    <input
                                        className="form-control"
                                        name="firstName"
                                        value={formData.firstName}
                                        onChange={handleChange}
                                        required
                                    />
                                </div>

                                <div className="col-md-6 mb-3">
                                    <label className="form-label">Фамилия</label>
                                    <input
                                        className="form-control"
                                        name="lastName"
                                        value={formData.lastName}
                                        onChange={handleChange}
                                        required
                                    />
                                </div>

                                <div className="col-md-6 mb-3">
                                    <label className="form-label">Имейл</label>
                                    <input
                                        type="email"
                                        className="form-control"
                                        name="email"
                                        value={formData.email}
                                        onChange={handleChange}
                                        required
                                    />
                                </div>

                                <div className="col-md-6 mb-3">
                                    <label className="form-label">Парола</label>
                                    <input
                                        type="password"
                                        className="form-control"
                                        name="password"
                                        value={formData.password}
                                        onChange={handleChange}
                                        minLength={6}
                                        required
                                    />
                                </div>

                                <div className="col-md-6 mb-3">
                                    <label className="form-label">Роля</label>
                                    <select
                                        className="form-select"
                                        name="role"
                                        value={formData.role}
                                        onChange={handleChange}
                                    >
                                        <option value="User">Потребител</option>
                                        <option value="Administrator">Администратор</option>
                                    </select>
                                </div>
                            </div>

                            <button type="submit" className="btn btn-success">
                                Създай потребител
                            </button>
                        </form>
                    </div>
                </div>
            )}

            <div className="card">
                <div className="card-body">
                    <h5 className="card-title">Регистрирани потребители</h5>

                    {loading ? (
                        <p>Зареждане...</p>
                    ) : (
                        <div className="table-responsive">
                            <table className="table table-striped">
                                <thead>
                                    <tr>
                                        <th>Име</th>
                                        <th>Фамилия</th>
                                        <th>Имейл</th>
                                        <th>Роля</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {users.map(user => (
                                        <tr key={user.id}>
                                            <td>{user.firstName}</td>
                                            <td>{user.lastName}</td>
                                            <td>{user.email}</td>
                                            <td>{user.roles?.join(", ")}</td>
                                        </tr>
                                    ))}

                                    {users.length === 0 && (
                                        <tr>
                                            <td colSpan="4" className="text-center">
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
        </div>
    );
}
