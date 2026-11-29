
import { Button, Form, Modal, Row, Col } from 'react-bootstrap';
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import Swal from 'sweetalert2';

// Преобразува датата в локална дата за DatePicker
const toDatePickerValue = (value) => {
    if (!value) return null;

    const datePart = String(value).substring(0, 10);
    const [year, month, day] = datePart.split('-').map(Number);

    if (!year || !month || !day) return null;

    return new Date(year, month - 1, day);
};

// Преобразува DatePicker датата в yyyy-MM-dd
const toApiDate = (date) => {
    if (!date) return "";

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
};

// eslint-disable-next-line react/prop-types
function CreateEditAlistsModal({
    showModal,
    showm,
    editIndex,
    formData,
    setFormData,
    handleAddOrEdit,
    patients,
    doctors,
    mkbs
}) {

    const handleClose = () => {
        showm(false);
    };

    const handleInputChange = (e) => {
        const { id, value } = e.target;

        setFormData({
            ...formData,
            [id]: value
        });
    };

    const handleEdit = () => {
        const requiredFields = [
            'date',
            'patientId',
            'doctorId',
            'mkbId',
            'mainDiagnose',
            'medHistory',
            'objState',
            'medResearch',
            'teraphy'
        ];

        const hasEmptyField = requiredFields.some((field) => {
            const value = formData[field];

            return value === null ||
                value === undefined ||
                String(value).trim() === '';
        });

        if (hasEmptyField) {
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
        <Modal show={showModal} onHide={handleClose} size="lg">
            <Modal.Header closeButton>
                <Modal.Title>
                    {editIndex !== null
                        ? 'Редакция на данни'
                        : 'Добави запис'}
                </Modal.Title>
            </Modal.Header>

            <Modal.Body>
                <Form>
                    <Row>
                        <Col md={6}>
                            <Form.Group className="mb-3">
                                <Form.Label>Дата</Form.Label>
                                <br />

                                <DatePicker
                                    selected={toDatePickerValue(formData.date)}
                                    onChange={(date) =>
                                        setFormData({
                                            ...formData,
                                            date: toApiDate(date)
                                        })
                                    }
                                    dateFormat="dd/MM/yyyy"
                                    className="form-control"
                                    placeholderText="Избери дата"
                                />
                            </Form.Group>
                        </Col>

                        <Col md={6}>
                            <Form.Group className="mb-3" controlId="patientId">
                                <Form.Label>Пациент</Form.Label>

                                <Form.Select
                                    value={formData.patientId}
                                    onChange={handleInputChange}
                                >
                                    <option value="">Избери пациент</option>

                                    {patients.map((patient) => (
                                        <option
                                            key={patient.id}
                                            value={patient.id}
                                        >
                                            {patient.name}
                                        </option>
                                    ))}
                                </Form.Select>
                            </Form.Group>
                        </Col>
                    </Row>

                    <Row>
                        <Col md={6}>
                            <Form.Group className="mb-3" controlId="doctorId">
                                <Form.Label>Доктор</Form.Label>

                                <Form.Select
                                    value={formData.doctorId}
                                    onChange={handleInputChange}
                                >
                                    <option value="">Избери доктор</option>

                                    {doctors.map((doctor) => (
                                        <option
                                            key={doctor.id}
                                            value={doctor.id}
                                        >
                                            {doctor.name}
                                        </option>
                                    ))}
                                </Form.Select>
                            </Form.Group>
                        </Col>

                        <Col md={6}>
                            <Form.Group className="mb-3" controlId="mkbId">
                                <Form.Label>МКБ</Form.Label>

                                <Form.Select
                                    value={formData.mkbId}
                                    onChange={handleInputChange}
                                >
                                    <option value="">Избери МКБ</option>

                                    {mkbs.map((mkb) => (
                                        <option
                                            key={mkb.id}
                                            value={mkb.id}
                                        >
                                            {mkb.code} - {mkb.text}
                                        </option>
                                    ))}
                                </Form.Select>
                            </Form.Group>
                        </Col>
                    </Row>

                    <Form.Group className="mb-3" controlId="mainDiagnose">
                        <Form.Label>Основна диагноза</Form.Label>

                        <Form.Control
                            type="text"
                            value={formData.mainDiagnose}
                            onChange={handleInputChange}
                        />
                    </Form.Group>

                    <Form.Group className="mb-3" controlId="medHistory">
                        <Form.Label>Анамнеза</Form.Label>

                        <Form.Control
                            as="textarea"
                            rows={2}
                            value={formData.medHistory}
                            onChange={handleInputChange}
                        />
                    </Form.Group>

                    <Form.Group className="mb-3" controlId="objState">
                        <Form.Label>Обективно състояние</Form.Label>

                        <Form.Control
                            as="textarea"
                            rows={2}
                            value={formData.objState}
                            onChange={handleInputChange}
                        />
                    </Form.Group>

                    <Form.Group className="mb-3" controlId="medResearch">
                        <Form.Label>Изследвания</Form.Label>

                        <Form.Control
                            as="textarea"
                            rows={2}
                            value={formData.medResearch}
                            onChange={handleInputChange}
                        />
                    </Form.Group>

                    <Form.Group className="mb-3" controlId="teraphy">
                        <Form.Label>Терапия</Form.Label>

                        <Form.Control
                            as="textarea"
                            rows={2}
                            value={formData.teraphy}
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

export default CreateEditAlistsModal;
