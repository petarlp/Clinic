
import * as request from "../lib/request";

const baseUrl = "/Recipes";

export const getAll = async () => {
    return await request.get(baseUrl);
};

export const getById = async (id) => {
    return await request.get(`${baseUrl}/${id}`);
};

export const del = async (id) => {
    return await request.remove(`${baseUrl}/${id}`);
};

export const update = async (id, formData) => {
    return await request.put(`${baseUrl}/${id}`, formData);
};

export const create = async (formData) => {
    return await request.post(baseUrl, formData);
};
