# المرحلة 1: بناء تطبيق Angular
FROM node:20-alpine AS build
WORKDIR /app

# نسخ ملفات الحزم أولاً لتسريع البناء في المرات القادمة
COPY package*.json ./
RUN npm ci --legacy-peer-deps

# نسخ باقي الكود وبناء التطبيق للإنتاج
COPY . .
RUN npm run build -- --configuration production

# المرحلة 2: تقديم الملفات باستخدام Nginx
FROM nginx:alpine AS final

# نسخ الملفات المبنية من المرحلة السابقة
# ⚠️ تنبيه: تأكد من مسار dist الصحيح (انظر الملاحظة أدناه)
COPY --from=build /app/dist/Farm/browser /usr/share/nginx/html

# نسخ إعدادات Nginx الخاصة بنا
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
