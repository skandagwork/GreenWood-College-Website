/**
 * Greenwood College Portal - Client Application Core
 * Handles SPA Routing, UI bindings, and API requests to C# EF Core / SQL Backend
 */

document.addEventListener('DOMContentLoaded', () => {
    // 1. Initial configuration
    const apiBase = window.location.origin + '/api';
    let studentsCache = [];
    let schemaCache = [];

    // 2. DOM Elements
    const views = {
        dashboard: document.getElementById('view-dashboard'),
        students: document.getElementById('view-students'),
        fees: document.getElementById('view-fees'),
        schema: document.getElementById('view-schema')
    };

    const navItems = {
        dashboard: document.getElementById('nav-dashboard'),
        students: document.getElementById('nav-students'),
        fees: document.getElementById('nav-fees'),
        schema: document.getElementById('nav-schema')
    };

    const pageTitle = document.getElementById('page-title');

    // 3. SPA Router
    function router() {
        const hash = window.location.hash || '#dashboard';
        const route = hash.substring(1);

        // Hide all views, deactivate all nav items
        Object.keys(views).forEach(k => {
            views[k].classList.add('hidden');
            navItems[k].classList.remove('active');
        });

        // Show active view, activate nav item
        if (views[route]) {
            views[route].classList.remove('hidden');
            navItems[route].classList.add('active');
            pageTitle.textContent = route.charAt(0).toUpperCase() + route.slice(1);
            
            // Trigger route-specific loads
            if (route === 'dashboard') loadDashboardData();
            if (route === 'students') loadStudentsData();
            if (route === 'fees') loadFeesPageData();
            if (route === 'schema') loadSchemaExplorerData();
        }
    }

    window.addEventListener('hashchange', router);
    // Initial routing
    router();

    // 4. API Core Service Helpers
    async function apiFetch(endpoint, options = {}) {
        try {
            const response = await fetch(`${apiBase}/${endpoint}`, options);
            if (!response.ok) {
                const text = await response.text();
                throw new Error(text || `Error ${response.status}`);
            }
            return await response.json();
        } catch (error) {
            console.error(`API Error (${endpoint}):`, error);
            showNotification(error.message, 'danger');
            throw error;
        }
    }

    // Custom notification banner helper
    function showNotification(message, type = 'success') {
        const banner = document.createElement('div');
        banner.style.position = 'fixed';
        banner.style.bottom = '24px';
        banner.style.right = '24px';
        banner.style.padding = '16px 24px';
        banner.style.borderRadius = '10px';
        banner.style.zIndex = '10000';
        banner.style.display = 'flex';
        banner.style.alignItems = 'center';
        banner.style.gap = '12px';
        banner.style.boxShadow = '0 10px 30px rgba(0,0,0,0.5)';
        banner.style.fontFamily = 'var(--font-heading)';
        banner.style.fontWeight = '600';
        banner.style.fontSize = '14px';
        banner.style.animation = 'modalShow 0.3s cubic-bezier(0.34, 1.56, 0.64, 1)';
        
        if (type === 'success') {
            banner.style.backgroundColor = 'hsl(145, 80%, 15%)';
            banner.style.border = '1px solid hsl(145, 80%, 45%)';
            banner.style.color = 'hsl(145, 80%, 65%)';
            banner.innerHTML = `<i class="fa-solid fa-circle-check"></i> <span>${message}</span>`;
        } else {
            banner.style.backgroundColor = 'hsl(355, 85%, 15%)';
            banner.style.border = '1px solid hsl(355, 85%, 60%)';
            banner.style.color = 'hsl(355, 85%, 65%)';
            banner.innerHTML = `<i class="fa-solid fa-circle-exclamation"></i> <span>${message}</span>`;
        }

        document.body.appendChild(banner);
        setTimeout(() => {
            banner.style.animation = 'fadeOut 0.3s ease-in';
            setTimeout(() => banner.remove(), 300);
        }, 4000);
    }

    // 5. Dashboard View Logic
    async function loadDashboardData() {
        const classListEl = document.getElementById('class-collections-list');
        const auditTimelineEl = document.getElementById('live-audit-timeline');

        try {
            // Fetch general dashboard statistics
            const stats = await apiFetch('dashboard');
            
            document.getElementById('stat-students-count').textContent = stats.totalStudents;
            document.getElementById('stat-fees-collected').textContent = `₹${stats.totalCollected.toLocaleString('en-IN', { minimumFractionDigits: 2 })}`;
            document.getElementById('stat-fees-pending').textContent = `₹${stats.totalPending.toLocaleString('en-IN', { minimumFractionDigits: 2 })}`;
            document.getElementById('stat-attendance-rate').textContent = `${stats.attendanceRate}%`;

            // Render Class Collections Bars
            classListEl.innerHTML = '';
            if (stats.classCollections.length === 0) {
                classListEl.innerHTML = '<div class="placeholder-loader">No active collections found.</div>';
            } else {
                stats.classCollections.forEach(c => {
                    const total = c.paid + c.balance;
                    const percent = total > 0 ? Math.round((c.paid / total) * 100) : 0;
                    
                    const itemHtml = `
                        <div class="class-item">
                            <div class="class-info-row">
                                <h4>${c.className}</h4>
                                <span>${percent}% Paid</span>
                            </div>
                            <div class="progress-bar-container">
                                <div class="progress-bar-fill" style="width: ${percent}%"></div>
                            </div>
                            <div class="class-sub-row">
                                <span>Collected: ₹${c.paid.toLocaleString('en-IN')}</span>
                                <span>Outstanding: ₹${c.balance.toLocaleString('en-IN')}</span>
                            </div>
                        </div>
                    `;
                    classListEl.insertAdjacentHTML('beforeend', itemHtml);
                });
            }

            // Fetch live database audits (triggered by SQL Trigger)
            const audits = await apiFetch('fee/audits');
            auditTimelineEl.innerHTML = '';
            if (audits.length === 0) {
                auditTimelineEl.innerHTML = '<div class="placeholder-loader">No audit logs recorded yet. Try making a payment!</div>';
            } else {
                audits.forEach(a => {
                    const timeString = new Date(a.editedDate).toLocaleString();
                    const auditHtml = `
                        <div class="audit-item">
                            <div class="audit-badge">Payment</div>
                            <div class="audit-details">
                                <p>${a.reason}</p>
                                <span class="audit-time"><i class="fa-regular fa-clock"></i> ${timeString}</span>
                            </div>
                        </div>
                    `;
                    auditTimelineEl.insertAdjacentHTML('beforeend', auditHtml);
                });
            }

        } catch (err) {
            classListEl.innerHTML = '<div class="placeholder-loader" style="color:var(--danger)">Error loading stats data.</div>';
            auditTimelineEl.innerHTML = '<div class="placeholder-loader" style="color:var(--danger)">Error loading audit logs.</div>';
        }
    }

    // 6. Students View Logic
    const admissionModal = document.getElementById('admission-modal');
    const attendanceModal = document.getElementById('attendance-modal');

    // Open Admission Registration
    document.getElementById('btn-open-admission').addEventListener('click', async () => {
        admissionModal.classList.remove('hidden');
        // Load classes dropdown
        const selectClass = document.getElementById('adm-class');
        selectClass.innerHTML = '<option value="">Select class standard...</option>';
        try {
            const classes = await apiFetch('student/classes');
            classes.forEach(c => {
                selectClass.insertAdjacentHTML('beforeend', `<option value="${c.id}">${c.className}</option>`);
            });
        } catch (e) {}
    });

    // Close Admission Modal
    document.getElementById('btn-close-admission').addEventListener('click', () => admissionModal.classList.add('hidden'));
    document.getElementById('btn-cancel-admission').addEventListener('click', () => admissionModal.classList.add('hidden'));

    // Handle Registration Submit (calls stored procedure)
    document.getElementById('admission-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const payload = {
            firstName: document.getElementById('adm-first-name').value,
            lastName: document.getElementById('adm-last-name').value,
            dob: document.getElementById('adm-dob').value,
            gender: parseInt(document.getElementById('adm-gender').value),
            mobileNo1: document.getElementById('adm-mobile').value,
            email: document.getElementById('adm-email').value,
            fatherName: document.getElementById('adm-father-name').value,
            fatherPhoneNo: document.getElementById('adm-father-phone').value,
            classStdId: parseInt(document.getElementById('adm-class').value)
        };

        try {
            const newStudent = await apiFetch('student', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            showNotification(`Admitted ${newStudent.firstName} successfully! Reg No: ${newStudent.studentNo}`);
            admissionModal.classList.add('hidden');
            document.getElementById('admission-form').reset();
            loadStudentsData(); // Reload table
        } catch (err) {}
    });

    // Load Students List
    async function loadStudentsData() {
        const tableBody = document.querySelector('#students-table tbody');
        tableBody.innerHTML = '<tr><td colspan="9" class="placeholder-loader">Loading student records...</td></tr>';
        
        try {
            studentsCache = await apiFetch('student');
            renderStudentsTable(studentsCache);
        } catch (err) {
            tableBody.innerHTML = '<tr><td colspan="9" class="placeholder-loader" style="color:var(--danger)">Failed to load student registry.</td></tr>';
        }
    }

    function renderStudentsTable(data) {
        const tableBody = document.querySelector('#students-table tbody');
        tableBody.innerHTML = '';
        
        if (data.length === 0) {
            tableBody.innerHTML = '<tr><td colspan="9" class="placeholder-loader">No student records found.</td></tr>';
            return;
        }

        data.forEach(s => {
            const genderText = s.gender === 1 ? 'Male' : s.gender === 2 ? 'Female' : 'Other';
            const statusClass = s.active ? 'badge-success' : 'badge-danger';
            const statusText = s.active ? 'Active' : 'Inactive';
            const toggleIcon = s.active ? 'fa-user-slash' : 'fa-user-check';
            const toggleTitle = s.active ? 'Deactivate Account' : 'Activate Account';
            
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td><strong>${s.studentNo}</strong></td>
                <td>
                    <div style="font-weight:600;color:var(--text-primary)">${s.firstName} ${s.lastName}</div>
                    <div style="font-size:11px;color:var(--text-muted)">${genderText}</div>
                </td>
                <td>${s.className}</td>
                <td>${s.rollNo || '--'}</td>
                <td>${s.fatherName || '--'}</td>
                <td>₹${(s.paidAmount || 0).toLocaleString('en-IN')}</td>
                <td><strong style="color:${s.balanceAmount > 0 ? 'var(--warning)' : 'var(--success)'}">₹${(s.balanceAmount || 0).toLocaleString('en-IN')}</strong></td>
                <td><span class="badge ${statusClass}">${statusText}</span></td>
                <td>
                    <div style="display:flex;gap:8px">
                        <button class="btn btn-secondary btn-sm btn-mark-att" data-id="${s.yearClassStudentId}" data-name="${s.firstName} ${s.lastName}" title="Mark Attendance">
                            <i class="fa-solid fa-clipboard-user"></i>
                        </button>
                        <button class="btn btn-secondary btn-sm btn-toggle-active" data-id="${s.studentId}" title="${toggleTitle}">
                            <i class="fa-solid ${toggleIcon}"></i>
                        </button>
                    </div>
                </td>
            `;
            tableBody.appendChild(tr);
        });

        // Attach event listeners to toggle actions (trigger SQL Server Trigger!)
        document.querySelectorAll('.btn-toggle-active').forEach(btn => {
            btn.addEventListener('click', async (e) => {
                const id = btn.dataset.id;
                try {
                    const updated = await apiFetch(`student/${id}/toggle`, { method: 'POST' });
                    showNotification(`Account status updated for ${updated.firstName}. User details synchronised via DB Trigger!`);
                    loadStudentsData();
                } catch (e) {}
            });
        });

        // Attach daily attendance marking
        document.querySelectorAll('.btn-mark-att').forEach(btn => {
            btn.addEventListener('click', () => {
                attendanceModal.classList.remove('hidden');
                document.getElementById('att-student-id').value = btn.dataset.id;
                document.getElementById('att-student-name').textContent = btn.dataset.name;
            });
        });
    }

    // Close Attendance Modal
    document.getElementById('btn-close-attendance').addEventListener('click', () => attendanceModal.classList.add('hidden'));
    document.getElementById('btn-cancel-attendance').addEventListener('click', () => attendanceModal.classList.add('hidden'));

    // Submit Attendance (stored procedure)
    document.getElementById('attendance-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const payload = {
            yearClassStudentId: parseInt(document.getElementById('att-student-id').value),
            present: document.getElementById('att-status').value === '1',
            employeeCode: document.getElementById('att-employee').value
        };

        try {
            await apiFetch('attendance', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            showNotification("Daily attendance recorded via sp_MarkAttendance!");
            attendanceModal.classList.add('hidden');
        } catch (e) {}
    });

    // Student Filter Search
    document.getElementById('student-search').addEventListener('input', (e) => {
        const query = e.target.value.toLowerCase().trim();
        if (!query) {
            renderStudentsTable(studentsCache);
            return;
        }
        const filtered = studentsCache.filter(s => 
            (s.firstName && s.firstName.toLowerCase().includes(query)) ||
            (s.lastName && s.lastName.toLowerCase().includes(query)) ||
            (s.studentNo && s.studentNo.toLowerCase().includes(query))
        );
        renderStudentsTable(filtered);
    });

    // 7. Fees & Receipts Logs View Logic
    async function loadFeesPageData() {
        // Load student select options
        const studentSelect = document.getElementById('payment-student');
        studentSelect.innerHTML = '<option value="">Choose Student...</option>';
        try {
            if (studentsCache.length === 0) {
                studentsCache = await apiFetch('student');
            }
            studentsCache.forEach(s => {
                if (s.active) {
                    studentSelect.insertAdjacentHTML('beforeend', `<option value="${s.yearClassStudentId}">${s.firstName} ${s.lastName} (${s.studentNo}) - Balance: ₹${s.balanceAmount}</option>`);
                }
            });
        } catch (e) {}

        // Load receipts view list
        loadReceiptsLog();
    }

    async function loadReceiptsLog() {
        const listEl = document.getElementById('receipts-log-list');
        listEl.innerHTML = '<div class="placeholder-loader">Loading fee receipts...</div>';
        
        try {
            const receipts = await apiFetch('fee/receipts');
            listEl.innerHTML = '';
            
            if (receipts.length === 0) {
                listEl.innerHTML = '<div class="placeholder-loader">No payment receipts registered.</div>';
                return;
            }

            receipts.forEach(r => {
                const dateStr = new Date(r.receiptDate).toLocaleDateString();
                const card = document.createElement('div');
                card.className = 'receipt-card';
                card.innerHTML = `
                    <div class="receipt-info">
                        <h4>Receipt #${r.receiptNumber}</h4>
                        <p>Student: <strong>${r.studentName}</strong> (${r.className})</p>
                        <span>Mapped View: <strong>vFeeReceiptDetails</strong> | Date: ${dateStr}</span>
                    </div>
                    <div class="receipt-amount">
                        <strong>₹${r.amountPaid.toLocaleString('en-IN', { minimumFractionDigits: 2 })}</strong>
                        ${r.concessionApplied > 0 ? `<span>Concession: ₹${r.concessionApplied.toLocaleString('en-IN')}</span>` : ''}
                    </div>
                `;
                listEl.appendChild(card);
            });
        } catch (err) {
            listEl.innerHTML = '<div class="placeholder-loader" style="color:var(--danger)">Failed to load receipt records.</div>';
        }
    }

    // Submit Payment (calls DB Audit Trigger!)
    document.getElementById('payment-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const payload = {
            yearClassStudentId: parseInt(document.getElementById('payment-student').value),
            amount: parseFloat(document.getElementById('payment-amount').value),
            concession: parseFloat(document.getElementById('payment-concession').value || 0),
            description: document.getElementById('payment-desc').value
        };

        try {
            const receipt = await apiFetch('fee/pay', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            showNotification(`Payment recorded! Generated Receipt #${receipt.receiptNumber}`);
            document.getElementById('payment-form').reset();
            
            // Reload all
            loadFeesPageData();
            // Force reload students cache
            studentsCache = [];
        } catch (err) {}
    });

    // 8. Dynamic Schema Explorer Logic
    async function loadSchemaExplorerData() {
        const listEl = document.getElementById('schema-tables-list');
        listEl.innerHTML = '<div class="placeholder-loader">Loading schema dictionary...</div>';
        
        try {
            schemaCache = await apiFetch('schema');
            renderSchemaSidebar(schemaCache);
        } catch (err) {
            listEl.innerHTML = '<div class="placeholder-loader" style="color:var(--danger)">Failed to fetch database schema.</div>';
        }
    }

    function renderSchemaSidebar(data) {
        const listEl = document.getElementById('schema-tables-list');
        listEl.innerHTML = '';

        if (data.length === 0) {
            listEl.innerHTML = '<div class="placeholder-loader">No schema metadata found.</div>';
            return;
        }

        data.forEach(table => {
            const item = document.createElement('div');
            item.className = 'schema-table-item';
            item.innerHTML = `
                <span class="table-name-text">${table.tableName}</span>
                <span>${table.columns.length} cols</span>
            `;
            
            item.addEventListener('click', () => {
                // Remove active class from all
                document.querySelectorAll('.schema-table-item').forEach(el => el.classList.remove('active'));
                item.classList.add('active');
                
                // Show details
                showTableDetails(table);
            });

            listEl.appendChild(item);
        });
    }

    function showTableDetails(table) {
        document.getElementById('schema-details-placeholder').classList.add('hidden');
        const detailsCard = document.getElementById('schema-details-card');
        detailsCard.classList.remove('hidden');

        document.getElementById('schema-detail-tablename').innerHTML = `Table: <strong style="color:var(--secondary)">${table.tableName}</strong>`;
        
        const tbody = document.querySelector('#schema-columns-table tbody');
        tbody.innerHTML = '';

        table.columns.forEach(col => {
            const isPrimaryKey = col.columnName.toLowerCase() === 'id';
            const colNameDisplay = isPrimaryKey 
                ? `<strong>${col.columnName}</strong> <i class="fa-solid fa-key" style="color:var(--warning);font-size:11px;margin-left:4px"></i>`
                : col.columnName;
                
            const maxLengthDisplay = col.maxLength && col.maxLength > 0 
                ? `(${col.maxLength})` 
                : col.maxLength === -1 
                    ? '(MAX)' 
                    : '';

            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${colNameDisplay}</td>
                <td><code style="color:var(--secondary)">${col.dataType.toUpperCase()}${maxLengthDisplay}</code></td>
                <td>${col.maxLength || '--'}</td>
                <td>${isPrimaryKey ? 'Identity Primary Key' : '<span style="color:var(--text-muted)">Nullable</span>'}</td>
            `;
            tbody.appendChild(tr);
        });
    }

    // Schema Search Box Filter
    document.getElementById('schema-table-search').addEventListener('input', (e) => {
        const query = e.target.value.toLowerCase().trim();
        if (!query) {
            renderSchemaSidebar(schemaCache);
            return;
        }
        const filtered = schemaCache.filter(t => t.tableName.toLowerCase().includes(query));
        renderSchemaSidebar(filtered);
    });

});
