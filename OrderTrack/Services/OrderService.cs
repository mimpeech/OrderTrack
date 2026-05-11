using MySql.Data.MySqlClient;
using OrderTrack.Infrastructure;
using System;
using System.Data;

namespace OrderTrack.Services
{
    public class OrderService
    {
        public DataTable GetOrders(string statusFilter)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT order_id, order_date, status, total_amount, payment_method, delivery_address, client_name, client_type, client_phone, manager_name, department_name FROM v_orders_full";
                if (!string.IsNullOrWhiteSpace(statusFilter))
                {
                    sql += " WHERE status = @status";
                }
                sql += " ORDER BY order_date DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (!string.IsNullOrWhiteSpace(statusFilter))
                    {
                        cmd.Parameters.AddWithValue("@status", statusFilter);
                    }

                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        var table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        public int CreateOrder(int clientId, int managerId, string paymentMethod, string deliveryAddress, string notes)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("sp_create_order", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_client_id", clientId);
                    cmd.Parameters.AddWithValue("p_manager_id", managerId);
                    cmd.Parameters.AddWithValue("p_payment_method", paymentMethod);
                    cmd.Parameters.AddWithValue("p_delivery_addr", deliveryAddress);
                    cmd.Parameters.AddWithValue("p_notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);

                    var outParam = new MySqlParameter("p_order_id", MySqlDbType.Int32)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outParam);
                    cmd.ExecuteNonQuery();
                    return Convert.ToInt32(outParam.Value);
                }
            }
        }

        public void AddOrderItem(int orderId, int productId, int quantity, decimal discountPct)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("sp_add_order_item", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_order_id", orderId);
                    cmd.Parameters.AddWithValue("p_product_id", productId);
                    cmd.Parameters.AddWithValue("p_quantity", quantity);
                    cmd.Parameters.AddWithValue("p_discount_pct", discountPct);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateOrderStatus(int orderId, string status)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                const string sql = "UPDATE orders SET status = @status WHERE order_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteOrder(int orderId)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                const string sql = "DELETE FROM orders WHERE order_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetOrderItems(int orderId)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                const string sql = @"SELECT o.order_id, o.order_date, c.full_name AS client_name, p.name AS product_name, p.category, oi.quantity, oi.unit_price, oi.discount_pct, ROUND(oi.quantity * oi.unit_price * (1 - oi.discount_pct / 100), 2) AS line_total
                                     FROM orders o
                                     JOIN order_items oi ON o.order_id = oi.order_id
                                     JOIN products p ON oi.product_id = p.product_id
                                     JOIN clients c ON o.client_id = c.client_id
                                     JOIN users u ON o.manager_id = u.user_id
                                     WHERE o.order_id = @orderId
                                     ORDER BY o.order_date DESC, o.order_id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        var table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }
    }
}
