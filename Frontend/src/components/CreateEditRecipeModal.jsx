
import { Button, Form, Modal, Row, Col } from 'react-bootstrap';
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import Swal from 'sweetalert2';

function CreateEditRecipeModal({
    showModal,
    showm,
    editIndex,
    formData,
    setFormData,
    handleAddOrEdit,
    patients,
    doctors,
    medicaments
}) {

    const handleClose = () => {
        showm(false);
    };

    const handleInputChange = (e) => {
        const { id, value } = e.target;
        setFormData({ ...formData, [id]: value });
    };

    const handleEdit = () => {
        if (
            !formData.date ||
            !formData.patientId ||
            !formData.doctorId ||
            !formData.medicamentId ||
            !formData.exec?.trim() ||
            !formData.medText?.trim()
        ) {
            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: "Моля попълнете всички полета",
            });
            return;
        }

        handleAddOrEdit();
    };

    return (
        <Modal show={showModal} onHide={handleClose}>
            <Modal.Header closeButton>
                <Modal.Title>
                    {editIndex !== null ? 'Редакция на данни' : 'Добави запис'}
                </Modal.Title>
            </Modal.Header>

            <Modal.Body>
                <Form>
                    <Row>
                        <Col md={6}>
                            <Form.Group className="mb-3" controlId="date">
                                <Form.Label>Дата</Form.Label>
                                <DatePicker
                                    selected={formData.date ? new Date(formData.date) : null}
                                    onChange={(date) => setFormData({ ...formData, date })}
                                    dateFormat="dd/MM/yyyy"
                                    className="form-control"
                                />
                            </Form.Group>
                        </Col>

                        <Col md={6}>
                            <Form.Group className="mb-3" controlId="patientId">
                                <Form.Label>Пациент</Form.Label>
                                <Form.Control
                                    as="select"
                                    id="patientId"
                                    value={formData.patientId || ""}
                                    onChange={handleInputChange}
                                >
                                    <option value="">Избери пациент</option>
                                    {patients.map(patient => (
                                        <option key={patient.id} value={patient.id}>
                                            {patient.name}
                                        </option>
                                    ))}
                                </Form.Control>
                            </Form.Group>
                        </Col>
                    </Row>

                    <Row>
                        <Col md={6}>
                            <Form.Group className="mb-3" controlId="doctorId">
                                <Form.Label>Доктор</Form.Label>
                                <Form.Control
                                    as="select"
                                    id="doctorId"
                                    value={formData.doctorId || ""}
                                    onChange={handleInputChange}
                                >
                                    <option value="">Избери доктор</option>
                                    {doctors.map(doctor => (
                                        <option key={doctor.id} value={doctor.id}>
                                            {doctor.name}
                                        </option>
                                    ))}
                                </Form.Control>
                            </Form.Group>
                        </Col>

                        <Col md={6}>
                            <Form.Group className="mb-3" controlId="medicamentId">
                                <Form.Label>Лекарство</Form.Label>
                                <Form.Control
                                    as="select"
                                    id="medicamentId"
                                    value={formData.medicamentId || ""}
                                    onChange={handleInputChange}
                                >
                                    <option value="">Избери лекарство</option>
                                    {medicaments.map(med => (
                                        <option key={med.id} value={med.id}>
                                            {med.name}
                                        </option>
                                    ))}
                                </Form.Control>
                            </Form.Group>
                        </Col>
                    </Row>

                    <Form.Group className="mb-3" controlId="exec">
                        <Form.Label>Отпускане</Form.Label>
                        <Form.Control
                            as="select"
                            id="exec"
                            value={formData.exec || ""}
                            onChange={handleInputChange}
                        >
                            <option value="">Изберете вид отпускане</option>
                            <option value="Еднократно">Еднократно</option>
                            <option value="Многократно">Многократно</option>
                        </Form.Control>
                    </Form.Group>

                    <Form.Group className="mb-3" controlId="medText">
                        <Form.Label>Прием</Form.Label>
                        <Form.Control
                            type="text"
                            id="medText"
                            placeholder="Начин на прием и дозировка"
                            value={formData.medText || ""}
                            onChange={handleInputChange}
                        />
                    </Form.Group>
                </Form>
            </Modal.Body>

            <Modal.Footer>
                <Button variant="secondary" onClick={handleClose}>
                    Отказ
                </Button>

                <Button variant="primary" onClick={handleEdit}>
                    {editIndex !== null ? 'Редактирай' : 'Добави'}
                </Button>
            </Modal.Footer>
        </Modal>
    );
}

export default CreateEditRecipeModal;
