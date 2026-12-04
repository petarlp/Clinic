import Modal from "react-bootstrap/Modal";
import Button from "react-bootstrap/Button";
import Form from "react-bootstrap/Form";

export default function CreateUsersModal({
    showModal,
    showm,
    formData,
    setFormData,
    handleAdd,
    isEdit
}) {

    const handleChange = (e) => {
        const { name, value } = e.target;

        setFormData(old => ({
            ...old,
            [name]: value
        }));
    };

    const handleSubmit = (e) => {
        e.preventDefault();
        handleAdd();
    };

    const handleClose = () => {
        showm(false);
    };

    return (
        <Modal
            show={showModal}
            onHide={handleClose}
            centered
        >
            <Modal.Header closeButton>
                <Modal.Title>
                    {isEdit
                        ? "Редакция на потребител"
                        : "Нов потребител"}
                </Modal.Title>
            </Modal.Header>

            <Form onSubmit={handleSubmit}>
                <Modal.Body>

                    <Form.Group className="mb-3">
                        <Form.Label>Име</Form.Label>
                        <Form.Control
                            type="text"
                            name="firstName"
                            value={formData.firstName || ""}
                            onChange={handleChange}
                            maxLength={50}
                            required
                        />
                    </Form.Group>

                    <Form.Group className="mb-3">
                        <Form.Label>Фамилия</Form.Label>
                        <Form.Control
                            type="text"
                            name="lastName"
                            value={formData.lastName || ""}
                            onChange={handleChange}
                            maxLength={50}
                            required
                        />
                    </Form.Group>

                    <Form.Group className="mb-3">
                        <Form.Label>Имейл</Form.Label>
                        <Form.Control
                            type="email"
                            name="email"
                            value={formData.email || ""}
                            onChange={handleChange}
                            required
                        />
                    </Form.Group>

                    <hr />

                    <h6 className="mb-3">
                        {isEdit ? "Смяна на парола" : "Парола"}
                    </h6>

                    <Form.Group className="mb-3">
                        <Form.Label>
                            {isEdit
                                ? "Нова парола (по желание)"
                                : "Парола"}
                        </Form.Label>

                        <Form.Control
                            type="password"
                            name="password"
                            value={formData.password || ""}
                            onChange={handleChange}
                            minLength={6}
                            required={!isEdit}
                            autoComplete="new-password"
                            placeholder={
                                isEdit
                                    ? "Остави празно, ако не искаш смяна"
                                    : "Въведи парола"
                            }
                        />

                        {isEdit && (
                            <Form.Text className="text-muted">
                                Ако не въведеш нова парола,
                                текущата ще остане непроменена.
                            </Form.Text>
                        )}
                    </Form.Group>

                    <hr />

                    <Form.Group className="mb-3">
                        <Form.Label>Роля</Form.Label>

                        <Form.Select
                            name="role"
                            value={formData.role || "User"}
                            onChange={handleChange}
                        >
                            <option value="User">
                                Потребител (Лекар)
                            </option>

                            <option value="Administrator">
                                Администратор
                            </option>
                        </Form.Select>
                    </Form.Group>

                    {formData.role === "User" && (
                        <>
                            <hr />

                            <h6 className="mb-3">
                                Данни за лекаря
                            </h6>

                            <Form.Group className="mb-3">
                                <Form.Label>УИН</Form.Label>

                                <Form.Control
                                    type="text"
                                    name="uin"
                                    value={formData.uin || ""}
                                    onChange={handleChange}
                                    required
                                />
                            </Form.Group>

                            <Form.Group className="mb-3">
                                <Form.Label>
                                    Код на специалност
                                </Form.Label>

                                <Form.Control
                                    type="text"
                                    name="codSpec"
                                    value={formData.codSpec || ""}
                                    onChange={handleChange}
                                    required
                                />
                            </Form.Group>

                            <Form.Group className="mb-3">
                                <Form.Label>Адрес</Form.Label>

                                <Form.Control
                                    type="text"
                                    name="address"
                                    value={formData.address || ""}
                                    onChange={handleChange}
                                    required
                                />
                            </Form.Group>
                        </>
                    )}

                </Modal.Body>

                <Modal.Footer>
                    <Button
                        variant="secondary"
                        onClick={handleClose}
                    >
                        Отказ
                    </Button>

                    <Button
                        variant="primary"
                        type="submit"
                    >
                        {isEdit
                            ? "Запази промените"
                            : "Създай потребител"}
                    </Button>
                </Modal.Footer>
            </Form>
        </Modal>
    );
}
