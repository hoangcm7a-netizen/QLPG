// Biến global
let faceMatcher = null;
let faceApiReady = false;

// Load dữ liệu training
async function loadTrainingData() {
    const labels = [
        'Hhoang2502',
        'LC Hung',
        'Lê Bảo',
        'Tien Dat'
    ];

    const faceDescriptors = [];

    for (const label of labels) {
        const descriptors = [];

        for (let i = 1; i <= 4; i++) {
            const image = await faceapi.fetchImage(`/Content/Scripts/data/${label}/${i}.jpeg`);
            const detection = await faceapi
                .detectSingleFace(image)
                .withFaceLandmarks()
                .withFaceDescriptor();

            descriptors.push(detection.descriptor);
        }

        faceDescriptors.push(new faceapi.LabeledFaceDescriptors(label, descriptors));

        Toastify({
            text: `Training xong dữ liệu của ${label}`
        }).showToast();
    }

    return faceDescriptors;
}

// Init Face API (chỉ load 1 lần duy nhất)
async function initFaceApi() {
    if (faceApiReady) return; // tránh load lại nhiều lần

    await Promise.all([
        faceapi.nets.ssdMobilenetv1.loadFromUri('/Content/Scripts/models'),
        faceapi.nets.faceLandmark68Net.loadFromUri('/Content/Scripts/models'),
        faceapi.nets.faceRecognitionNet.loadFromUri('/Content/Scripts/models')
    ]);

    const trainingData = await loadTrainingData();
    faceMatcher = new faceapi.FaceMatcher(trainingData, 0.6);

    Toastify({ text: '🎉 Tải xong model nhận diện' }).showToast();
    faceApiReady = true;
}

// Gọi init ngay khi load site
initFaceApi();
