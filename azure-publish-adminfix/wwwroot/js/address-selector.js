(() => {
    "use strict";

    const picker = document.querySelector("[data-address-picker]");
    if (!picker) return;

    const provinceSelect = picker.querySelector("[data-province]");
    const districtSelect = picker.querySelector("[data-district]");
    const wardSelect = picker.querySelector("[data-ward]");
    const status = document.querySelector("[data-address-status]");
    const apiBase = "https://provinces.open-api.vn/api/v1";
    let provinces = [];
    let wardRequest = 0;

    const normalize = (value = "") => value
        .normalize("NFD")
        .replace(/[\u0300-\u036f]/g, "")
        .replace(/^(tinh|thanh pho|quan|huyen|thi xa|thi tran|phuong|xa)\s+/i, "")
        .trim()
        .toLowerCase();

    const findByName = (items, name) => items.find(item => normalize(item.name) === normalize(name));
    const setStatus = (message, error = false) => {
        if (!status) return;
        status.textContent = message;
        status.classList.toggle("is-error", error);
    };
    const fillSelect = (select, items, placeholder, selectedName = "") => {
        select.replaceChildren(new Option(placeholder, ""));
        items.forEach(item => select.add(new Option(item.name, item.name)));
        const selected = findByName(items, selectedName);
        if (selected) select.value = selected.name;
        else if (selectedName) {
            select.add(new Option(selectedName, selectedName));
            select.value = selectedName;
        }
    };

    const loadWards = async (district, selectedName = "") => {
        const requestId = ++wardRequest;
        wardSelect.disabled = true;
        fillSelect(wardSelect, [], "Đang tải phường/xã...");
        if (!district) {
            fillSelect(wardSelect, [], "Chọn quận/huyện trước");
            return;
        }
        setStatus("Đang tải danh sách phường/xã...");
        try {
            const response = await fetch(`${apiBase}/d/${district.code}?depth=2`);
            if (!response.ok) throw new Error("ward-request-failed");
            const data = await response.json();
            if (requestId !== wardRequest) return;
            fillSelect(wardSelect, data.wards || [], "Chọn phường/xã", selectedName);
            wardSelect.disabled = false;
            setStatus("Đã tải danh sách địa chỉ. Chọn lần lượt tỉnh, huyện và xã.");
        } catch {
            if (requestId !== wardRequest) return;
            fillSelect(wardSelect, [], "Không tải được phường/xã", selectedName);
            wardSelect.disabled = false;
            setStatus("Không thể tải danh sách phường/xã. Bạn có thể giữ lại địa chỉ đã lưu và thử lại sau.", true);
        }
    };

    const loadDistricts = async (province, selectedDistrict = "", selectedWard = "") => {
        fillSelect(districtSelect, province?.districts || [], "Chọn quận/huyện", selectedDistrict);
        districtSelect.disabled = !province;
        const district = findByName(province?.districts || [], districtSelect.value);
        await loadWards(district, selectedWard);
    };

    provinceSelect.addEventListener("change", async () => {
        const province = findByName(provinces, provinceSelect.value);
        await loadDistricts(province);
    });
    districtSelect.addEventListener("change", async () => {
        const province = findByName(provinces, provinceSelect.value);
        const district = findByName(province?.districts || [], districtSelect.value);
        await loadWards(district);
    });

    (async () => {
        const selectedProvince = provinceSelect.dataset.selected || "";
        const selectedDistrict = districtSelect.dataset.selected || "";
        const selectedWard = wardSelect.dataset.selected || "";
        provinceSelect.disabled = true;
        try {
            const response = await fetch(`${apiBase}/?depth=2`);
            if (!response.ok) throw new Error("province-request-failed");
            provinces = await response.json();
            fillSelect(provinceSelect, provinces, "Chọn tỉnh/thành phố", selectedProvince);
            provinceSelect.disabled = false;
            const province = findByName(provinces, provinceSelect.value);
            await loadDistricts(province, selectedDistrict, selectedWard);
        } catch {
            fillSelect(provinceSelect, [], "Không tải được tỉnh/thành phố", selectedProvince);
            provinceSelect.disabled = false;
            districtSelect.disabled = false;
            wardSelect.disabled = false;
            setStatus("Không thể tải dữ liệu địa giới lúc này. Địa chỉ đã lưu vẫn được giữ nguyên; vui lòng thử tải lại trang.", true);
        }
    })();
})();
