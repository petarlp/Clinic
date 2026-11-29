import * as request from "../lib/request";

const baseUrl = "/Mkbs";

export const getAll = () => request.get(baseUrl);

export const getById = (id) => request.get(`${baseUrl}/${id}`);

export const create = (formData) => request.post(baseUrl, formData);

export const update = (id, formData) =>
    request.put(`${baseUrl}/${id}`, formData);

export const del = (id) => request.remove(`${baseUrl}/${id}`);
